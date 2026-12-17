namespace KomfortOtdykh.Models;

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public string Description { get; set; } = "";
    public ICollection<Tour> Tours { get; set; } = new List<Tour>();
}

public class Client
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? PassportNumber { get; set; }
    public DateOnly? BirthDate { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public class Tour
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
    public string Title { get; set; } = "";
    public string City { get; set; } = "";
    public string Hotel { get; set; } = "";
    public string Description { get; set; } = "";
    public string MealPlan { get; set; } = "";
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal Price { get; set; }
    public int SeatsTotal { get; set; }
    public bool IsPublished { get; set; } = true;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public class Booking
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public int TourId { get; set; }
    public Tour Tour { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; }
    public int Persons { get; set; }
    public decimal TotalPrice { get; set; }
    public BookingStatus Status { get; set; }
    public string? Comment { get; set; }
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

public class Payment
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTimeOffset PaidAt { get; set; }
    public string? Note { get; set; }
}

public class AdminUser
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string DisplayName { get; set; } = "";
}

public enum BookingStatus
{
    New,
    Confirmed,
    Cancelled,
    Completed
}

public enum PaymentMethod
{
    Card,
    Cash,
    Transfer
}

public enum PaymentStatus
{
    Pending,
    Paid,
    Refunded
}
