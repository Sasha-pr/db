using KomfortOtdykh.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace KomfortOtdykh.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IConfiguration config)
    {
        if (!await db.AdminUsers.AnyAsync())
        {
            db.AdminUsers.Add(new AdminUser
            {
                Login = config["Admin:Login"] ?? "admin",
                PasswordHash = PasswordHasher.Hash(config["Admin:Password"] ?? "Admin123!"),
                DisplayName = config["Admin:DisplayName"] ?? "Администратор"
            });
            await db.SaveChangesAsync();
        }

        if (await db.Countries.AnyAsync())
            return;

        var turkey = Country("Турция", "TR", "Море, короткие перелёты и города, в которые не нужно ехать на неделю ради одного дня.");
        var egypt = Country("Египет", "EG", "Тёплое море зимой. Подходит, когда хочется купаться, а не смотреть по три города в день.");
        var italy = Country("Италия", "IT", "Один регион за поездку: город, еда и море без чемодана в каждом отеле.");
        var greece = Country("Греция", "GR", "Острова и спокойный темп. Хорошо весной, пока ещё не жарко и не тесно.");
        var emirates = Country("ОАЭ", "AE", "Короткая поездка, где пляж и город укладываются в одни выходные с запасом.");
        var thailand = Country("Таиланд", "TH", "Длинный перелёт и мягкая зима. Один берег на весь отдых, без ежедневных переездов.");
        db.Countries.AddRange(turkey, egypt, italy, greece, emirates, thailand);
        await db.SaveChangesAsync();

        var antalya = Tour(turkey.Id, "Анталья, неделя у моря", "Анталья", "Lara Beach Resort",
            "Один отель на всю неделю, без переездов. Пляж через дорогу, два дня свободные и один — в старый город, если захочется.",
            "Всё включено", new DateOnly(2027, 1, 10), new DateOnly(2027, 1, 17), 74500, 24, true);
        var istanbul = Tour(turkey.Id, "Стамбул без спешки", "Стамбул", "Sultan Inn",
            "Четыре ночи в Султанахмете. Паром на азиатскую сторону, базар без беготни и один день совсем без программы.",
            "Завтраки", new DateOnly(2027, 2, 12), new DateOnly(2027, 2, 16), 62800, 18, true);
        var cappadocia = Tour(turkey.Id, "Каппадокия, маленькая группа", "Гёреме", "Cave Suites",
            "Четыре дня: шары на рассвете и долина без толпы в программе. Группа маленькая, места заканчиваются быстро.",
            "Завтраки", new DateOnly(2027, 3, 20), new DateOnly(2027, 3, 24), 56000, 5, true);
        var kemer = Tour(turkey.Id, "Кемер, бархатный сезон", "Кемер", "Pine House",
            "Прошедший заезд. Оставлен в базе, чтобы было видно завершённые заявки и оплаты.",
            "Всё включено", new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 8), 68900, 18, false);
        var hurghada = Tour(egypt.Id, "Хургада зимой", "Хургада", "Coral Sea",
            "Тёплое море в январе и риф рядом с отелем. Для тех, кто хочет купаться, а не переезжать между городами.",
            "Всё включено", new DateOnly(2027, 1, 24), new DateOnly(2027, 1, 31), 81200, 20, true);
        var sharm = Tour(egypt.Id, "Шарм-эш-Шейх и лодка", "Шарм-эш-Шейх", "Reef Oasis",
            "Спокойный отель и две вылазки к рифу уже в цене. Остальные дни можно не планировать.",
            "Завтраки и ужины", new DateOnly(2027, 3, 6), new DateOnly(2027, 3, 13), 86800, 16, true);
        var rome = Tour(italy.Id, "Рим, один район", "Рим", "Hotel Trastevere",
            "Неделя в Трастевере. Колизей и Ватикан с гидом в разные дни, остальное — пешком и без спешки.",
            "Завтраки", new DateOnly(2027, 4, 4), new DateOnly(2027, 4, 11), 124000, 14, true);
        var crete = Tour(greece.Id, "Крит без переездов", "Ретимно", "Creta Blue",
            "Без островных паромов. Море, два маленьких города и машина на два дня, если захочется уехать дальше пляжа.",
            "Завтраки", new DateOnly(2027, 5, 16), new DateOnly(2027, 5, 23), 109500, 16, true);
        var dubai = Tour(emirates.Id, "Дубай на шесть дней", "Дубай", "Marina View",
            "Пляж и город в одной поездке. Выезд в пустыню стоит отдельным днём, его можно снять.",
            "Завтраки", new DateOnly(2027, 2, 2), new DateOnly(2027, 2, 7), 97800, 20, true);
        var phuket = Tour(thailand.Id, "Пхукет, длинный берег", "Карон", "Karon Palm",
            "Один пляж на весь отдых. Вечера свободные, одна поездка на острова уже включена.",
            "Завтраки", new DateOnly(2027, 1, 18), new DateOnly(2027, 1, 29), 132000, 12, true);

        db.Tours.AddRange(antalya, istanbul, cappadocia, kemer, hurghada, sharm, rome, crete, dubai, phuket);
        await db.SaveChangesAsync();

        var maria = Client("Иванова Мария Сергеевна", "maria.ivanova@mail.ru", "+7 903 111-22-33", "4512 883411", new DateOnly(1992, 4, 18), At(2026, 12, 2, 11, 20));
        var alexey = Client("Петров Алексей Дмитриевич", "alexey.petrov@mail.ru", "+7 916 220-18-40", "4508 119023", new DateOnly(1988, 11, 2), At(2026, 12, 14, 16, 5));
        var elena = Client("Соколова Елена Игоревна", "elena.sokolova@gmail.com", "+7 925 774-09-15", "4515 330198", new DateOnly(1996, 7, 29), At(2026, 12, 8, 13, 40));
        var artem = Client("Ким Артём Владимирович", "artem.kim@mail.ru", "+7 903 540-66-21", "4519 772640", new DateOnly(1990, 1, 14), At(2026, 10, 12, 10, 0));
        var darya = Client("Орлова Дарья Павловна", "darya.orlova@yandex.ru", "+7 999 318-44-07", "4511 908833", new DateOnly(1999, 9, 3), At(2026, 12, 11, 18, 15));
        var igor = Client("Никитин Игорь Павлович", "igor.nikitin@mail.ru", "+7 903 700-15-42", "4520 661274", new DateOnly(1985, 6, 9), At(2026, 12, 9, 12, 10));
        db.Clients.AddRange(maria, alexey, elena, artem, darya, igor);
        await db.SaveChangesAsync();

        var mariaAntalya = Booking(maria.Id, antalya, 2, BookingStatus.Confirmed, "Просим номера рядом: едем с ребёнком 10 лет.", At(2026, 12, 2, 11, 30));
        var alexeyDubai = Booking(alexey.Id, dubai, 1, BookingStatus.New, "Место у окна в самолёте — хорошо, но не принципиально.", At(2026, 12, 14, 16, 12));
        var elenaRome = Booking(elena.Id, rome, 2, BookingStatus.Confirmed, "Нужен тихий номер, вид не важен.", At(2026, 12, 8, 13, 50));
        var artemKemer = Booking(artem.Id, kemer, 2, BookingStatus.Completed, null, At(2026, 10, 12, 10, 15));
        var daryaPhuket = Booking(darya.Id, phuket, 1, BookingStatus.Cancelled, "Отпуск не согласовали.", At(2026, 12, 11, 18, 20));
        var igorCappadocia = Booking(igor.Id, cappadocia, 4, BookingStatus.Confirmed, "Едем семьёй, четверо взрослых.", At(2026, 12, 9, 12, 20));
        var kimHurghada = Booking(artem.Id, hurghada, 2, BookingStatus.Confirmed, "Хотим маски напрокат, если это есть в отеле.", At(2026, 12, 15, 9, 40));
        db.Bookings.AddRange(mariaAntalya, alexeyDubai, elenaRome, artemKemer, daryaPhuket, igorCappadocia, kimHurghada);
        await db.SaveChangesAsync();

        db.Payments.AddRange(
            Pay(mariaAntalya.Id, 149000, PaymentMethod.Card, PaymentStatus.Paid, At(2026, 12, 3, 15, 0), "Полная оплата картой в офисе"),
            Pay(elenaRome.Id, 124000, PaymentMethod.Card, PaymentStatus.Paid, At(2026, 12, 10, 12, 30), "Предоплата 50%"),
            Pay(artemKemer.Id, 137800, PaymentMethod.Cash, PaymentStatus.Paid, At(2026, 10, 20, 11, 0), "Наличные, поездка завершена"),
            Pay(igorCappadocia.Id, 224000, PaymentMethod.Card, PaymentStatus.Paid, At(2026, 12, 10, 18, 5), "Оплата за четверых"),
            Pay(kimHurghada.Id, 50000, PaymentMethod.Transfer, PaymentStatus.Pending, At(2026, 12, 16, 10, 20), "Перевод ещё не дошёл"));
        await db.SaveChangesAsync();
    }

    private static DateTimeOffset At(int year, int month, int day, int hour, int minute) =>
        new(year, month, day, hour, minute, 0, TimeSpan.FromHours(3));

    private static Country Country(string name, string code, string description) => new()
    {
        Name = name,
        Code = code,
        Description = description
    };

    private static Tour Tour(
        int countryId, string title, string city, string hotel, string description,
        string meal, DateOnly start, DateOnly end, decimal price, int seats, bool published) => new()
    {
        CountryId = countryId,
        Title = title,
        City = city,
        Hotel = hotel,
        Description = description,
        MealPlan = meal,
        StartDate = start,
        EndDate = end,
        Price = price,
        SeatsTotal = seats,
        IsPublished = published
    };

    private static Client Client(string name, string email, string phone, string passport, DateOnly birth, DateTimeOffset created) => new()
    {
        FullName = name,
        Email = email,
        Phone = phone,
        PassportNumber = passport,
        BirthDate = birth,
        CreatedAt = created
    };

    private static Booking Booking(int clientId, Tour tour, int persons, BookingStatus status, string? comment, DateTimeOffset created) => new()
    {
        ClientId = clientId,
        TourId = tour.Id,
        Persons = persons,
        TotalPrice = tour.Price * persons,
        Status = status,
        Comment = comment,
        CreatedAt = created
    };

    private static Payment Pay(int bookingId, decimal amount, PaymentMethod method, PaymentStatus status, DateTimeOffset at, string note) => new()
    {
        BookingId = bookingId,
        Amount = amount,
        Method = method,
        Status = status,
        PaidAt = at,
        Note = note
    };
}
