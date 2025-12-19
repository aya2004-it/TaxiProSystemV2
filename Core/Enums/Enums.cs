namespace TaxiProSystemV2.Core.Enums
{
    public enum UserRole
    {
        Passenger,
        Driver
    }

    public enum Gender
    {
        Male,
        Female
    }

    public enum VehicleType
    {
        Economy,
        Luxury,
        SUV
    }

    public enum TripStatus
    {
        Pending,
        Accepted,
        InProgress,
        Completed,
        Cancelled
    }

    public enum PaymentMethod
    {
        Cash,
        CreditCard,
        PayPal
    }
}