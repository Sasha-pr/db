using KomfortOtdykh.Data;
using Microsoft.EntityFrameworkCore;

namespace KomfortOtdykh.Services;

public class PaymentService
{
    private readonly AppDbContext _db;

    public PaymentService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<PaymentResponse>> ListAsync(int? bookingId)
    {
        var query = Ready();
        if (bookingId is int id)
            query = query.Where(p => p.BookingId == id);
        var payments = await query.OrderByDescending(p => p.PaidAt).ToListAsync();
        return payments.Select(Map).ToList();
    }

    public async Task<PaymentResponse?> GetAsync(int id)
    {
        var payment = await Ready().FirstOrDefaultAsync(p => p.Id == id);
        return payment is null ? null : Map(payment);
    }

    public async Task<PaymentResponse> CreateAsync(PaymentInput input)
    {
        var booking = await _db.Bookings.Include(b => b.Payments).FirstOrDefaultAsync(b => b.Id == input.BookingId)
            ?? throw new AppException("Заявка не найдена.", StatusCodes.Status404NotFound);
        if (booking.Status == BookingStatus.Cancelled)
            throw new AppException("Нельзя добавить оплату к отменённой заявке.");

        EnsureAmount(booking, input.Amount, input.Status, null);
        var payment = new Payment
        {
            BookingId = booking.Id,
            Amount = input.Amount,
            Method = input.Method,
            Status = input.Status,
            PaidAt = input.PaidAt ?? DateTimeOffset.Now,
            Note = Format.Clean(input.Note)
        };
        booking.Payments.Add(payment);
        ConfirmIfCovered(booking);
        await _db.SaveChangesAsync();
        return (await GetAsync(payment.Id))!;
    }

    public async Task<PaymentResponse> UpdateAsync(int id, PaymentInput input)
    {
        var payment = await _db.Payments
            .Include(p => p.Booking).ThenInclude(b => b.Payments)
            .FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new AppException("Оплата не найдена.", StatusCodes.Status404NotFound);

        if (payment.Booking.Status == BookingStatus.Cancelled && input.Status != PaymentStatus.Refunded)
            throw new AppException("По отменённой заявке можно оформить только возврат.");

        EnsureAmount(payment.Booking, input.Amount, input.Status, payment.Id);
        payment.Amount = input.Amount;
        payment.Method = input.Method;
        payment.Status = input.Status;
        payment.PaidAt = input.PaidAt ?? payment.PaidAt;
        payment.Note = Format.Clean(input.Note);
        ConfirmIfCovered(payment.Booking);
        await _db.SaveChangesAsync();
        return (await GetAsync(id))!;
    }

    public async Task DeleteAsync(int id)
    {
        var payment = await _db.Payments.FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new AppException("Оплата не найдена.", StatusCodes.Status404NotFound);
        _db.Payments.Remove(payment);
        await _db.SaveChangesAsync();
    }

    private static void EnsureAmount(Booking booking, decimal amount, PaymentStatus status, int? exceptId)
    {
        var others = booking.Payments.Where(p => p.Id != exceptId).ToList();
        var net = PaymentMath.NetPaid(others);
        var reserved = PaymentMath.Reserved(others);

        if (status is PaymentStatus.Paid or PaymentStatus.Pending)
        {
            var room = booking.TotalPrice - reserved;
            if (amount > room)
            {
                throw new AppException(room <= 0
                    ? "Заявка уже закрыта оплатами."
                    : $"Можно провести не больше {Format.Money(room)}.");
            }
        }

        if (status == PaymentStatus.Refunded && amount > net)
        {
            throw new AppException(net <= 0
                ? "Возвращать нечего: оплат нет."
                : $"К возврату не больше {Format.Money(net)}.");
        }
    }

    private static void ConfirmIfCovered(Booking booking)
    {
        if (booking.Status == BookingStatus.New && PaymentMath.NetPaid(booking.Payments) >= booking.TotalPrice)
            booking.Status = BookingStatus.Confirmed;
    }

    private IQueryable<Payment> Ready() =>
        _db.Payments
            .AsNoTracking()
            .Include(p => p.Booking).ThenInclude(b => b.Client)
            .Include(p => p.Booking).ThenInclude(b => b.Tour);

    private static PaymentResponse Map(Payment payment) => new(
        payment.Id,
        payment.BookingId,
        payment.Booking.Client.FullName,
        payment.Booking.Tour.Title,
        payment.Amount,
        payment.Method,
        payment.Status,
        payment.PaidAt,
        payment.Note);
}
