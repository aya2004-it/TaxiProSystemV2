namespace TaxiProSystemV2.Core.Patterns.Behavioral.PricingStrategy
{
    // 1. استراتيجية الاقتصادي: سعر الكيلو 2 دينار
    public class EconomyPricingStrategy : IPricingStrategy
    {
        public decimal CalculatePrice(double distanceInKm)
        {
            decimal baseFare = 5.0m; // فتحة العداد
            decimal ratePerKm = 2.0m;
            return baseFare + (decimal)distanceInKm * ratePerKm;
        }
    }

    // 2. استراتيجية الفاخر: سعر الكيلو 5 دينار
    public class LuxuryPricingStrategy : IPricingStrategy
    {
        public decimal CalculatePrice(double distanceInKm)
        {
            decimal baseFare = 15.0m; // فتحة العداد أغلى
            decimal ratePerKm = 5.0m;
            return baseFare + (decimal)distanceInKm * ratePerKm;
        }
    }

    // 3. استراتيجية العائلي: سعر الكيلو 3.5 دينار
    public class SuvPricingStrategy : IPricingStrategy
    {
        public decimal CalculatePrice(double distanceInKm)
        {
            decimal baseFare = 10.0m;
            decimal ratePerKm = 3.5m;
            return baseFare + (decimal)distanceInKm * ratePerKm;
        }
    }
}