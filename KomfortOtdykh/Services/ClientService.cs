using KomfortOtdykh.Data;
using Microsoft.EntityFrameworkCore;

namespace KomfortOtdykh.Services;

public class ClientService
{
    private readonly AppDbContext _db;

    public ClientService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<ClientResponse>> ListAsync(string? search)
    {
        var query = _db.Clients.AsNoTracking().Include(c => c.Bookings).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c =>
                c.FullName.Contains(term) ||
                c.Email.Contains(term) ||
                c.Phone.Contains(term));
        }

        var clients = await query.OrderBy(c => c.FullName).ToListAsync();
        return clients.Select(Map).ToList();
    }

    public async Task<ClientResponse?> GetAsync(int id)
    {
        var client = await _db.Clients.AsNoTracking().Include(c => c.Bookings).FirstOrDefaultAsync(c => c.Id == id);
        return client is null ? null : Map(client);
    }

    public async Task<ClientResponse> CreateAsync(ClientInput input)
    {
        var client = new Client { CreatedAt = DateTimeOffset.Now };
        Apply(client, input);
        await EnsureEmailAsync(client.Email, null);
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();
        return (await GetAsync(client.Id))!;
    }

    public async Task<ClientResponse> UpdateAsync(int id, ClientInput input)
    {
        var client = await _db.Clients.FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new AppException("Клиент не найден.", StatusCodes.Status404NotFound);
        Apply(client, input);
        await EnsureEmailAsync(client.Email, id);
        await _db.SaveChangesAsync();
        return (await GetAsync(id))!;
    }

    public async Task DeleteAsync(int id)
    {
        var client = await _db.Clients.Include(c => c.Bookings).FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new AppException("Клиент не найден.", StatusCodes.Status404NotFound);
        if (client.Bookings.Count > 0)
            throw new AppException("У клиента есть заявки. Сначала разберите их.", StatusCodes.Status409Conflict);
        _db.Clients.Remove(client);
        await _db.SaveChangesAsync();
    }

    private async Task EnsureEmailAsync(string email, int? exceptId)
    {
        if (await _db.Clients.AnyAsync(c => c.Id != exceptId && c.Email == email))
            throw new AppException("Клиент с такой почтой уже есть.");
    }

    private static void Apply(Client client, ClientInput input)
    {
        if (input.BirthDate is DateOnly birth && birth > DateOnly.FromDateTime(DateTime.Today))
            throw new AppException("Дата рождения ещё не наступила.");

        client.FullName = input.FullName.Trim();
        client.Email = input.Email.Trim().ToLowerInvariant();
        client.Phone = input.Phone.Trim();
        client.PassportNumber = Format.Clean(input.PassportNumber);
        client.BirthDate = input.BirthDate;
    }

    private static ClientResponse Map(Client client) => new(
        client.Id,
        client.FullName,
        client.Email,
        client.Phone,
        client.PassportNumber,
        client.BirthDate,
        client.CreatedAt,
        client.Bookings.Count);
}
