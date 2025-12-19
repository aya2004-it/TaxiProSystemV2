namespace TaxiProSystemV2.Core.Entities
{
    public class Passenger : User
    {
        public string PreferredPayment { get; set; }
        public int TotalRides { get; set; }
    }
}