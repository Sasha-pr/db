namespace KomfortOtdykh.Contracts;

public class LoginInput
{
    [Required(ErrorMessage = "Введите логин")]
    public string Login { get; set; } = "";

    [Required(ErrorMessage = "Введите пароль")]
    public string Password { get; set; } = "";
}

public record LoginResponse(string Token, string DisplayName, DateTimeOffset ExpiresAt);

public class CountryInput
{
    [Required(ErrorMessage = "Укажите название")]
    [StringLength(80, ErrorMessage = "Название длиннее 80 символов")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Укажите код")]
    [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "Код — две латинские буквы, например TR")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "Добавьте короткое описание")]
    [StringLength(500, ErrorMessage = "Описание длиннее 500 символов")]
    public string Description { get; set; } = "";
}

public record CountryResponse(
    int Id,
    string Name,
    string Code,
    string Description,
    int TourCount,
    int OpenTourCount);

public class ClientInput
{
    [Required(ErrorMessage = "Укажите имя и фамилию")]
    [StringLength(120)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Укажите почту")]
    [EmailAddress(ErrorMessage = "Почта выглядит неверно")]
    [StringLength(160)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Укажите телефон")]
    [RegularExpression(@"^[0-9+\-()\s]{6,32}$", ErrorMessage = "Телефон: цифры, пробелы, +, скобки")]
    public string Phone { get; set; } = "";

    [StringLength(32)]
    public string? PassportNumber { get; set; }

    public DateOnly? BirthDate { get; set; }
}

public record ClientResponse(
    int Id,
    string FullName,
    string Email,
    string Phone,
    string? PassportNumber,
    DateOnly? BirthDate,
    DateTimeOffset CreatedAt,
    int BookingCount);

public class TourInput
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите страну")]
    public int CountryId { get; set; }

    [Required(ErrorMessage = "Укажите название")]
    [StringLength(140)]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Укажите город")]
    [StringLength(80)]
    public string City { get; set; } = "";

    [Required(ErrorMessage = "Укажите отель")]
    [StringLength(140)]
    public string Hotel { get; set; } = "";

    [Required(ErrorMessage = "Добавьте описание")]
    [StringLength(2000, ErrorMessage = "Описание длиннее 2000 символов")]
    public string Description { get; set; } = "";

    [Required(ErrorMessage = "Укажите, какое питание входит")]
    [StringLength(80)]
    public string MealPlan { get; set; } = "";

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    [Range(typeof(decimal), "1", "10000000", ErrorMessage = "Укажите цену за человека")]
    public decimal Price { get; set; }

    [Range(1, 500, ErrorMessage = "Число мест — от 1 до 500")]
    public int SeatsTotal { get; set; }

    public bool IsPublished { get; set; } = true;
}

public record TourResponse(
    int Id,
    int CountryId,
    string CountryName,
    string CountryCode,
    string Title,
    string City,
    string Hotel,
    string Description,
    string MealPlan,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal Price,
    int SeatsTotal,
    int SeatsTaken,
    int SeatsLeft,
    bool IsPublished);

public class BookingRequestInput
{
    [Required(ErrorMessage = "Укажите имя и фамилию")]
    [StringLength(120)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Укажите почту")]
    [EmailAddress(ErrorMessage = "Почта выглядит неверно")]
    [StringLength(160)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Укажите телефон")]
    [RegularExpression(@"^[0-9+\-()\s]{6,32}$", ErrorMessage = "Телефон: цифры, пробелы, +, скобки")]
    public string Phone { get; set; } = "";

    [StringLength(32)]
    public string? PassportNumber { get; set; }

    [Range(1, 8, ErrorMessage = "В одной заявке от 1 до 8 человек")]
    public int Persons { get; set; } = 2;

    [StringLength(500)]
    public string? Comment { get; set; }
}

public class StaffBookingInput
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите клиента")]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите тур")]
    public int TourId { get; set; }

    [Range(1, 8, ErrorMessage = "В одной заявке от 1 до 8 человек")]
    public int Persons { get; set; } = 1;

    [StringLength(500)]
    public string? Comment { get; set; }
}

public class BookingUpdateInput
{
    [Range(1, 8, ErrorMessage = "В одной заявке от 1 до 8 человек")]
    public int Persons { get; set; }

    public BookingStatus Status { get; set; }

    [StringLength(500)]
    public string? Comment { get; set; }
}

public record BookingResponse(
    int Id,
    int ClientId,
    string ClientName,
    string ClientPhone,
    string ClientEmail,
    int TourId,
    string TourTitle,
    string CountryName,
    DateOnly StartDate,
    DateOnly EndDate,
    int Persons,
    decimal PricePerPerson,
    decimal TotalPrice,
    decimal PaidAmount,
    decimal Debt,
    BookingStatus Status,
    string? Comment,
    DateTimeOffset CreatedAt);

public class PaymentInput
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите заявку")]
    public int BookingId { get; set; }

    [Range(typeof(decimal), "0.01", "100000000", ErrorMessage = "Укажите сумму")]
    public decimal Amount { get; set; }

    public PaymentMethod Method { get; set; } = PaymentMethod.Card;

    public PaymentStatus Status { get; set; } = PaymentStatus.Paid;

    public DateTimeOffset? PaidAt { get; set; }

    [StringLength(300)]
    public string? Note { get; set; }
}

public record PaymentResponse(
    int Id,
    int BookingId,
    string ClientName,
    string TourTitle,
    decimal Amount,
    PaymentMethod Method,
    PaymentStatus Status,
    DateTimeOffset PaidAt,
    string? Note);

public class HomeViewModel
{
    public IReadOnlyList<CountryResponse> Countries { get; set; } = [];
    public IReadOnlyList<TourResponse> Upcoming { get; set; } = [];
    public TourResponse? Next { get; set; }
}

public class TourListViewModel
{
    public string? CountryCode { get; set; }
    public string? CountryName { get; set; }
    public IReadOnlyList<CountryResponse> Countries { get; set; } = [];
    public IReadOnlyList<TourResponse> Tours { get; set; } = [];
}

public class TourPageViewModel
{
    public TourResponse Tour { get; set; } = null!;
    public BookingRequestInput Form { get; set; } = new();
}

public class TourFormViewModel
{
    public TourInput Input { get; set; } = new();
    public IReadOnlyList<CountryResponse> Countries { get; set; } = [];
}

public class ClientListViewModel
{
    public string? Search { get; set; }
    public IReadOnlyList<ClientResponse> Clients { get; set; } = [];
}

public class BookingListViewModel
{
    public BookingStatus? Status { get; set; }
    public IReadOnlyList<BookingResponse> Bookings { get; set; } = [];
}

public class StaffBookingFormViewModel
{
    public StaffBookingInput Input { get; set; } = new();
    public IReadOnlyList<ClientResponse> Clients { get; set; } = [];
    public IReadOnlyList<TourResponse> Tours { get; set; } = [];
}

public class BookingEditViewModel
{
    public BookingResponse Booking { get; set; } = null!;
    public BookingUpdateInput Input { get; set; } = new();
    public IReadOnlyList<PaymentResponse> Payments { get; set; } = [];
    public PaymentInput Payment { get; set; } = new();
}

public class PaymentFormViewModel
{
    public int Id { get; set; }
    public PaymentInput Input { get; set; } = new();
    public IReadOnlyList<BookingResponse> Bookings { get; set; } = [];
    public bool LockBooking { get; set; }
    public string BookingLabel { get; set; } = "";
}

public class DashboardViewModel
{
    public int CountryCount { get; set; }
    public int OpenTourCount { get; set; }
    public int ClientCount { get; set; }
    public int OpenBookingCount { get; set; }
    public decimal Cash { get; set; }
    public decimal Debt { get; set; }
    public IReadOnlyList<BookingResponse> Recent { get; set; } = [];
    public IReadOnlyList<TourResponse> FewSeats { get; set; } = [];
}
