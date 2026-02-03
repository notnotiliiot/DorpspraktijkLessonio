namespace DorpspraktijkLessonio.Domain.Enums;

public enum RegistrationStatus
{
    Registered,      // Initial state
    Confirmed,       // Attendance confirmed by trainer
    NoShow,          // Marked as no-show
    Cancelled        // Cancelled by customer
}
