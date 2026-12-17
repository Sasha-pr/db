using KomfortOtdykh.Data;
using Microsoft.EntityFrameworkCore;

namespace KomfortOtdykh.Services;

public class DashboardService
{
    private readonly AppDbContext _db;
    private readonly BookingService _bookings;
    private readonly CatalogService _catalog;

    public DashboardService(AppDbContext db, BookingService bookings, CatalogService catalog)
    {
        _db = db;
        _bookings = bookings;
        _catalog = catalog;
    }

    public async Task<DashboardViewModel> GetAsync()
    {
        var paid = await _db.Payments.Where(p => p.Status == PaymentStatus.Paid).SumAsync(p => (decimal?)p.Amount) ?? 0m;
        var refunded = await _db.Payments.Where(p => p.Status == PaymentStatus.Refunded).SumAsync(p => (decimal?)p.Amount) ?? 0m;

        var live = await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Payments)
            .Where(b => b.Status != BookingStatus.Cancelled)
            .ToListAsync();

        var debt = live.Sum(b => Math.Max(0, b.TotalPrice - PaymentMath.NetPaid(b.Payments)));
        var recent = await _bookings.ListAsync(null, null, null);
        var tours = await _catalog.ListToursAsync(null, null, published: true, upcomingOnly: true);

        return new DashboardViewModel
        {
            CountryCount = await _db.Countries.CountAsync(),
            OpenTourCount = tours.Count,
            ClientCount = await _db.Clients.CountAsync(),
            OpenBookingCount = await _db.Bookings.CountAsync(b =>
                b.Status == BookingStatus.New || b.Status == BookingStatus.Confirmed),
            Cash = paid - refunded,
            Debt = debt,
            Recent = recent.Take(6).ToList(),
            FewSeats = tours.Where(t => t.SeatsLeft <= 4).OrderBy(t => t.SeatsLeft).Take(4).ToList()
        };
    }
}
