using KomfortOtdykh.Data;
using Microsoft.EntityFrameworkCore;

namespace KomfortOtdykh.Services;

public class CatalogService
{
    private readonly AppDbContext _db;

    public CatalogService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CountryResponse>> ListCountriesAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var countries = await _db.Countries
            .AsNoTracking()
            .Include(c => c.Tours)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return countries.Select(c => new CountryResponse(
            c.Id,
            c.Name,
            c.Code,
            c.Description,
            c.Tours.Count,
            c.Tours.Count(t => t.IsPublished && t.StartDate >= today))).ToList();
    }

    public async Task<CountryResponse?> GetCountryAsync(int id)
    {
        var countries = await ListCountriesAsync();
        return countries.FirstOrDefault(c => c.Id == id);
    }

    public async Task<CountryResponse> CreateCountryAsync(CountryInput input)
    {
        var country = new Country();
        Apply(country, input);
        await EnsureUniqueAsync(country.Name, country.Code, null);
        _db.Countries.Add(country);
        await _db.SaveChangesAsync();
        return (await GetCountryAsync(country.Id))!;
    }

    public async Task<CountryResponse> UpdateCountryAsync(int id, CountryInput input)
    {
        var country = await _db.Countries.FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new AppException("Страна не найдена.", StatusCodes.Status404NotFound);
        Apply(country, input);
        await EnsureUniqueAsync(country.Name, country.Code, id);
        await _db.SaveChangesAsync();
        return (await GetCountryAsync(id))!;
    }

    public async Task DeleteCountryAsync(int id)
    {
        var country = await _db.Countries.Include(c => c.Tours).FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new AppException("Страна не найдена.", StatusCodes.Status404NotFound);
        if (country.Tours.Count > 0)
            throw new AppException("Сначала уберите туры по этой стране.", StatusCodes.Status409Conflict);
        _db.Countries.Remove(country);
        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<TourResponse>> ListToursAsync(
        string? countryCode,
        int? countryId,
        bool? published,
        bool upcomingOnly)
    {
        var query = _db.Tours
            .AsNoTracking()
            .Include(t => t.Country)
            .Include(t => t.Bookings)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(countryCode))
        {
            var code = countryCode.Trim().ToUpperInvariant();
            query = query.Where(t => t.Country.Code == code);
        }

        if (countryId is int id)
            query = query.Where(t => t.CountryId == id);

        if (published is bool flag)
            query = query.Where(t => t.IsPublished == flag);

        if (upcomingOnly)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            query = query.Where(t => t.StartDate >= today);
        }

        var tours = await query.OrderBy(t => t.StartDate).ThenBy(t => t.Title).ToListAsync();
        return tours.Select(Map).ToList();
    }

    public async Task<TourResponse?> GetTourAsync(int id)
    {
        var tour = await _db.Tours
            .AsNoTracking()
            .Include(t => t.Country)
            .Include(t => t.Bookings)
            .FirstOrDefaultAsync(t => t.Id == id);
        return tour is null ? null : Map(tour);
    }

    public async Task<TourResponse> CreateTourAsync(TourInput input)
    {
        await EnsureCountryAsync(input.CountryId);
        var tour = new Tour();
        Apply(tour, input, taken: 0);
        _db.Tours.Add(tour);
        await _db.SaveChangesAsync();
        return (await GetTourAsync(tour.Id))!;
    }

    public async Task<TourResponse> UpdateTourAsync(int id, TourInput input)
    {
        var tour = await _db.Tours.Include(t => t.Bookings).FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new AppException("Тур не найден.", StatusCodes.Status404NotFound);
        await EnsureCountryAsync(input.CountryId);
        var taken = tour.Bookings.Where(b => b.Status != BookingStatus.Cancelled).Sum(b => b.Persons);
        Apply(tour, input, taken);
        await _db.SaveChangesAsync();
        return (await GetTourAsync(id))!;
    }

    public async Task DeleteTourAsync(int id)
    {
        var tour = await _db.Tours.Include(t => t.Bookings).FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new AppException("Тур не найден.", StatusCodes.Status404NotFound);
        if (tour.Bookings.Count > 0)
            throw new AppException("У тура есть заявки. Сначала разберите их.", StatusCodes.Status409Conflict);
        _db.Tours.Remove(tour);
        await _db.SaveChangesAsync();
    }

    private async Task EnsureCountryAsync(int countryId)
    {
        if (!await _db.Countries.AnyAsync(c => c.Id == countryId))
            throw new AppException("Выберите страну из списка.");
    }

    private async Task EnsureUniqueAsync(string name, string code, int? exceptId)
    {
        if (await _db.Countries.AnyAsync(c => c.Id != exceptId && c.Code == code))
            throw new AppException("Страна с таким кодом уже есть.");
        if (await _db.Countries.AnyAsync(c => c.Id != exceptId && c.Name == name))
            throw new AppException("Страна с таким названием уже есть.");
    }

    private static void Apply(Country country, CountryInput input)
    {
        country.Name = input.Name.Trim();
        country.Code = input.Code.Trim().ToUpperInvariant();
        country.Description = input.Description.Trim();
    }

    private static void Apply(Tour tour, TourInput input, int taken)
    {
        if (input.EndDate < input.StartDate || input.StartDate.Year < 2000)
            throw new AppException("Проверьте даты: окончание не раньше начала.");
        if (input.SeatsTotal < taken)
            throw new AppException($"Уже занято {Format.Places(taken)}. Мест в туре не может быть меньше.");

        tour.CountryId = input.CountryId;
        tour.Title = input.Title.Trim();
        tour.City = input.City.Trim();
        tour.Hotel = input.Hotel.Trim();
        tour.Description = input.Description.Trim();
        tour.MealPlan = input.MealPlan.Trim();
        tour.StartDate = input.StartDate;
        tour.EndDate = input.EndDate;
        tour.Price = input.Price;
        tour.SeatsTotal = input.SeatsTotal;
        tour.IsPublished = input.IsPublished;
    }

    public static TourResponse Map(Tour tour)
    {
        var taken = tour.Bookings.Where(b => b.Status != BookingStatus.Cancelled).Sum(b => b.Persons);
        return new TourResponse(
            tour.Id,
            tour.CountryId,
            tour.Country.Name,
            tour.Country.Code,
            tour.Title,
            tour.City,
            tour.Hotel,
            tour.Description,
            tour.MealPlan,
            tour.StartDate,
            tour.EndDate,
            tour.Price,
            tour.SeatsTotal,
            taken,
            Math.Max(0, tour.SeatsTotal - taken),
            tour.IsPublished);
    }
}
