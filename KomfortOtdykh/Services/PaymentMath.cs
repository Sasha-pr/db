namespace KomfortOtdykh.Services;

public static class PaymentMath
{
    public static decimal NetPaid(IEnumerable<Payment> payments) =>
        payments.Sum(p => p.Status switch
        {
            PaymentStatus.Paid => p.Amount,
            PaymentStatus.Refunded => -p.Amount,
            _ => 0m
        });

    public static decimal Reserved(IEnumerable<Payment> payments) =>
        payments.Sum(p => p.Status switch
        {
            PaymentStatus.Paid => p.Amount,
            PaymentStatus.Pending => p.Amount,
            PaymentStatus.Refunded => -p.Amount,
            _ => 0m
        });
}
