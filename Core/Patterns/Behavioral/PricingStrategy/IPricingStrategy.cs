namespace TaxiProSystemV2.Core.Patterns.Behavioral.PricingStrategy
{
    // الواجهة الموحدة لجميع طرق حساب الأسعار
    public interface IPricingStrategy
    {
        decimal CalculatePrice(double distanceInKm);
    }
}