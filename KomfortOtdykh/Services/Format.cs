namespace KomfortOtdykh.Services;

public static class Format
{
    private static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");

    private static readonly string[] Months =
    [
        "", "января", "февраля", "марта", "апреля", "мая", "июня",
        "июля", "августа", "сентября", "октября", "ноября", "декабря"
    ];

    public static string Money(decimal value)
    {
        var text = value == decimal.Truncate(value)
            ? value.ToString("N0", Ru)
            : value.ToString("N2", Ru);
        return text + " \u20bd";
    }

    public static string Count(int n, string one, string few, string many)
    {
        var n100 = Math.Abs(n) % 100;
        var n10 = Math.Abs(n) % 10;
        if (n100 is >= 11 and <= 14)
            return $"{n} {many}";
        if (n10 == 1)
            return $"{n} {one}";
        if (n10 is >= 2 and <= 4)
            return $"{n} {few}";
        return $"{n} {many}";
    }

    public static string Places(int n) => Count(n, "место", "места", "мест");
    public static string ToursWord(int n) => Count(n, "тур", "тура", "туров");
    public static string Nights(DateOnly start, DateOnly end) =>
        Count(Math.Max(0, end.DayNumber - start.DayNumber), "ночь", "ночи", "ночей");

    public static string SeatsLeft(int left) => left <= 0 ? "Мест нет" : $"Свободно {Places(left)}";

    public static string Range(DateOnly start, DateOnly end)
    {
        if (start == end)
            return $"{start.Day} {Months[start.Month]} {start.Year}";
        if (start.Month == end.Month && start.Year == end.Year)
            return $"{start.Day}–{end.Day} {Months[start.Month]} {start.Year}";
        if (start.Year == end.Year)
            return $"{start.Day} {Months[start.Month]} – {end.Day} {Months[end.Month]} {start.Year}";
        return $"{start.Day} {Months[start.Month]} {start.Year} – {end.Day} {Months[end.Month]} {end.Year}";
    }

    public static string Day(DateOnly date) => $"{date.Day} {Months[date.Month]} {date.Year}";

    public static string When(DateTimeOffset value) =>
        value.ToLocalTime().ToString("d MMMM yyyy, HH:mm", Ru);

    public static string Accent(string code) => code.ToUpperInvariant() switch
    {
        "TR" => "#c4552a",
        "EG" => "#a67c12",
        "IT" => "#2f6f4e",
        "GR" => "#1d6fb8",
        "AE" => "#8d5a2b",
        "TH" => "#0f7a78",
        _ => "#0e6b66"
    };

    public static string StatusLabel(BookingStatus status) => status switch
    {
        BookingStatus.New => "Новая",
        BookingStatus.Confirmed => "Подтверждена",
        BookingStatus.Cancelled => "Отменена",
        BookingStatus.Completed => "Завершена",
        _ => status.ToString()
    };

    public static string StatusClass(BookingStatus status) => status switch
    {
        BookingStatus.New => "pill pill-new",
        BookingStatus.Confirmed => "pill pill-ok",
        BookingStatus.Cancelled => "pill pill-muted",
        BookingStatus.Completed => "pill pill-ink",
        _ => "pill"
    };

    public static string PayStatusLabel(PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => "Ожидает",
        PaymentStatus.Paid => "Оплачен",
        PaymentStatus.Refunded => "Возврат",
        _ => status.ToString()
    };

    public static string PayStatusClass(PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => "pill pill-warn",
        PaymentStatus.Paid => "pill pill-ok",
        PaymentStatus.Refunded => "pill pill-muted",
        _ => "pill"
    };

    public static string MethodLabel(PaymentMethod method) => method switch
    {
        PaymentMethod.Card => "Карта",
        PaymentMethod.Cash => "Наличные",
        PaymentMethod.Transfer => "Перевод",
        _ => method.ToString()
    };

    public static string? Clean(string? value)
    {
        var text = value?.Trim();
        return string.IsNullOrEmpty(text) ? null : text;
    }
}
