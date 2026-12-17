using KomfortOtdykh.Data;
using Microsoft.EntityFrameworkCore;

namespace KomfortOtdykh.Services;

public class BookingService
{
    private readonly AppDbContext _db;

    public BookingService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<BookingResponse>> ListAsync(BookingStatus? status, int? clientId, int? tourId)
    {
        var query = Ready();
        if (status is BookingStatus value)
            query = query.Where(b => b.Status == value);
        if (clientId is int person)
            query = query.Where(b => b.ClientId == person);
        if (tourId is int tour)
            query = query.Where(b => b.TourId == tour);

        var bookings = await query.OrderByDescending(b => b.CreatedAt).ToListAsync();
        return bookings.Select(Map).ToList();
    }

    public async Task<BookingResponse?> GetAsync(int id)
    {
        var booking = await Ready().FirstOrDefaultAsync(b => b.Id == id);
        return booking is null ? null : Map(booking);
    }

    public async Task<BookingResponse> CreateRequestAsync(int tourId, BookingRequestInput input)
    {
        var tour = await _db.Tours.Include(t => t.Bookings).Include(t => t.Country)
            .FirstOrDefaultAsync(t => t.Id == tourId)
            ?? throw new AppException("Тур не найден.", StatusCodes.Status404NotFound);

        if (!tour.IsPublished || tour.StartDate < DateOnly.FromDateTime(DateTime.Today))
            throw new AppException("На этот тур больше нельзя оставить заявку.");

        EnsureSeats(tour, input.Persons, null);
        var client = await FindOrCreateAsync(input);
        if (client.Id == 0)
            await _db.SaveChangesAsync();

        var booking = NewBooking(client.Id, tour, input.Persons, input.Comment);
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        return (await GetAsync(booking.Id))!;
    }

    public async Task<BookingResponse> CreateForClientAsync(StaffBookingInput input)
    {
        if (!await _db.Clients.AnyAsync(c => c.Id == input.ClientId))
            throw new AppException("Клиент не найден.", StatusCodes.Status404NotFound);

        var tour = await _db.Tours.Include(t => t.Bookings).FirstOrDefaultAsync(t => t.Id == input.TourId)
            ?? throw new AppException("Тур не найден.", StatusCodes.Status404NotFound);

        EnsureSeats(tour, input.Persons, null);
        var booking = NewBooking(input.ClientId, tour, input.Persons, input.Comment);
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        return (await GetAsync(booking.Id))!;
    }

    public async Task<BookingResponse> UpdateAsync(int id, BookingUpdateInput input)
    {
        var booking = await _db.Bookings
            .Include(b => b.Payments)
            .Include(b => b.Tour).ThenInclude(t => t.Bookings)
            .FirstOrDefaultAsync(b => b.Id == id)
            ?? throw new AppException("Заявка не найдена.", StatusCodes.Status404NotFound);

        if (input.Status != BookingStatus.Cancelled)
            EnsureSeats(booking.Tour, input.Persons, booking.Id);

        var unit = booking.Persons == 0 ? booking.Tour.Price : booking.TotalPrice / booking.Persons;
        var newTotal = decimal.Round(unit * input.Persons, 2, MidpointRounding.AwayFromZero);
        var net = PaymentMath.NetPaid(booking.Payments);
        if (net > newTotal)
            throw new AppException("Оплат больше, чем новая стоимость. Сначала оформите возврат.");

        booking.Persons = input.Persons;
        booking.TotalPrice = newTotal;
        booking.Status = input.Status;
        booking.Comment = Format.Clean(input.Comment);
        await _db.SaveChangesAsync();
        return (await GetAsync(id))!;
    }

    public async Task DeleteAsync(int id)
    {
        var booking = await _db.Bookings.Include(b => b.Payments).FirstOrDefaultAsync(b => b.Id == id)
            ?? throw new AppException("Заявка не найдена.", StatusCodes.Status404NotFound);
        if (booking.Payments.Count > 0)
            throw new AppException("Сначала удалите оплаты по этой заявке.", StatusCodes.Status409Conflict);
        _db.Bookings.Remove(booking);
        await _db.SaveChangesAsync();
    }

    private IQueryable<Booking> Ready() =>
        _db.Bookings
            .AsNoTracking()
            .Include(b => b.Client)
            .Include(b => b.Payments)
            .Include(b => b.Tour).ThenInclude(t => t.Country);

    private async Task<Client> FindOrCreateAsync(BookingRequestInput input)
    {
        var email = input.Email.Trim().ToLowerInvariant();
        var existing = await _db.Clients.FirstOrDefaultAsync(c => c.Email == email);
        if (existing is not null)
            return existing;

        var client = new Client
        {
            FullName = input.FullName.Trim(),
            Email = email,
            Phone = input.Phone.Trim(),
            PassportNumber = Format.Clean(input.PassportNumber),
            CreatedAt = DateTimeOffset.Now
        };
        _db.Clients.Add(client);
        return client;
    }

    private static Booking NewBooking(int clientId, Tour tour, int persons, string? comment) => new()
    {
        ClientId = clientId,
        TourId = tour.Id,
        Persons = persons,
        TotalPrice = tour.Price * persons,
        Status = BookingStatus.New,
        Comment = Format.Clean(comment),
        CreatedAt = DateTimeOffset.Now
    };

    private static void EnsureSeats(Tour tour, int persons, int? exceptBookingId)
    {
        var taken = tour.Bookings
            .Where(b => b.Id != exceptBookingId && b.Status != BookingStatus.Cancelled)
            .Sum(b => b.Persons);
        var left = tour.SeatsTotal - taken;
        if (persons > left)
        {
            throw new AppException(left <= 0
                ? "На этот тур не осталось мест."
                : $"Свободно только {Format.Places(left)}.");
        }
    }

    public static BookingResponse Map(Booking booking)
    {
        var net = PaymentMath.NetPaid(booking.Payments);
        var unit = booking.Persons == 0 ? 0 : decimal.Round(booking.TotalPrice / booking.Persons, 2, MidpointRounding.AwayFromZero);
        return new BookingResponse(
            booking.Id,
            booking.ClientId,
            booking.Client.FullName,
            booking.Client.Phone,
            booking.Client.Email,
            booking.TourId,
            booking.Tour.Title,
            booking.Tour.Country.Name,
            booking.Tour.StartDate,
            booking.Tour.EndDate,
            booking.Persons,
            unit,
            booking.TotalPrice,
            net,
            booking.TotalPrice - net,
            booking.Status,
            booking.Comment,
            booking.CreatedAt);
    }
}
