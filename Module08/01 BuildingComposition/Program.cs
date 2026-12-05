var apartment = new Apartment("APT-001", "4B", 4, 85.5, 3, 2, 1500m, 3000m);

apartment.ApplyDiscount(1200m, DateTime.UtcNow.AddMonths(2));
apartment.MarkAsReserved();
apartment.AssignTenant("TEN-101", "Alice Martin",
    leaseStart: DateTime.UtcNow,
    leaseEnd: DateTime.UtcNow.AddYears(1),
    depositPaid: 3000m,
    isRenewable: true);

// Everything comes from one object — no clear ownership
Console.WriteLine(apartment.StatusInfo.Status);                   // StatusInfo responsibility
Console.WriteLine(apartment.LeaseInfo.CurrentTenantName);        // LeaseInfo responsibility
Console.WriteLine(apartment.GetEffectiveRent());       // PricingInfo responsibility
Console.WriteLine(apartment.GetTotalMoveInCost());     // PricingInfo responsibility
Console.WriteLine(apartment.GetRemainingLeaseDays());  // LeaseInfo responsibility
