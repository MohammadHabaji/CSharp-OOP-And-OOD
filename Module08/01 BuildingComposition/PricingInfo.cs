class PricingInfo
{
    // Financials & Pricing 
    public decimal MonthlyRent { get; set; }
    public decimal SecurityDeposit { get; set; }
    public decimal MaintenanceFee { get; set; }
    public decimal? DiscountedRent { get; set; }
    public DateTime? DiscountExpiresOn { get; set; }

    //  Financials & Pricing Behaviors

    public decimal GetEffectiveRent()
    {
        return HasActiveDiscount() ? DiscountedRent!.Value : MonthlyRent;
    }

    public void ApplyDiscount(decimal discountedRent, DateTime expiresOn)
    {
        if (discountedRent >= MonthlyRent)
        {
            throw new ArgumentException("Discounted rent must be less than the base rent.");
        }

        if (expiresOn <= DateTime.UtcNow)
        {
            throw new ArgumentException("Discount expiry date must be in the future.");
        }

        DiscountedRent = discountedRent;
        DiscountExpiresOn = expiresOn;
    }

    public void RemoveDiscount()
    {
        DiscountedRent = null;
        DiscountExpiresOn = null;
    }

    public bool HasActiveDiscount()
    {
        return DiscountedRent.HasValue &&
               DiscountExpiresOn.HasValue &&
               DiscountExpiresOn.Value >= DateTime.UtcNow;
    }

    public decimal GetDiscountAmount()
    {
        return HasActiveDiscount() ? MonthlyRent - DiscountedRent!.Value : 0;
    }
    public decimal GetTotalMoveInCost()
    {
        return GetEffectiveRent() + SecurityDeposit;
    }
    public decimal GetAnnualRevenue()
    {
        return GetEffectiveRent() * 12;
    }
    public decimal GetTotalMonthlyCost()
    {
        return GetEffectiveRent() + MaintenanceFee;
    }

}