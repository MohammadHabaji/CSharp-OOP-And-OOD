
class Apartment
{
    // Identity 
    public string ApartmentId { get; set; } = string.Empty;
    public string? UnitNumber { get; set; }
    public int Floor { get; set; }

    public PhysicalSpecInfo PhysicalSpecInfo { get; set; }
    public PricingInfo PricingInfo { get; set; }
    public StatusInfo StatusInfo { get; set; }
    public LeaseInfo LeaseInfo { get; set; }
    public MaintenanceInfo MaintenanceInfo { get; set; }
    public AmenitiesInfo AmenitiesInfo { get; set; }
    public Apartment(string apartmentId, string unitNumber, int floor,
                     double areaSqMeters, int numberOfRooms, int numberOfBathrooms,
                     decimal monthlyRent, decimal securityDeposit)
    {
        ApartmentId = apartmentId;
        UnitNumber = unitNumber;
        Floor = floor;
        PhysicalSpecInfo = new PhysicalSpecInfo
        {
            AreaSqMeters = areaSqMeters,
            NumberOfRooms = numberOfRooms,
            NumberOfBathrooms = numberOfBathrooms
        };
        PricingInfo = new PricingInfo
        {
            MonthlyRent = monthlyRent,
            SecurityDeposit = securityDeposit
        };
        LeaseInfo = new();
        StatusInfo = new StatusInfo
        {
            Status = "Available"
        };
        MaintenanceInfo = new MaintenanceInfo
        {
            MaintenanceCount = 0
        };
        AmenitiesInfo = new();
    }
    public bool IsAvailable()
    {
        return StatusInfo.IsAvailable();
    }

    public bool WillBeAvailableBy(DateTime date)
    {
        return StatusInfo.WillBeAvailableBy(date);
    }

    public void UpdateStatus(string newStatus)
    {
        StatusInfo.UpdateStatus(newStatus);
    }

    public void MarkAsAvailable(DateTime? availableFrom = null)
    {
        StatusInfo.MarkAsAvailable(availableFrom);
    }

    public void MarkAsReserved(DateTime? reservedAt = null)
    {
        StatusInfo.MarkAsReserved(reservedAt);
    }

    public void MarkAsUnderMaintenance(DateTime? startedAt = null)
    {
        StatusInfo.MarkAsUnderMaintenance(startedAt);
    }

    public void MarkAsOccupied(DateTime? occupiedAt = null)
    {
        StatusInfo.MarkAsOccupied(occupiedAt);
    }

    public void CancelReservation()
    {
        StatusInfo.CancelReservation();
    }

    public string GetStatusSummary()
    {
        return $"Unit {UnitNumber} is {StatusInfo.GetStatusSummary()}";
    }

    public void AssignTenant(string tenantId, string tenantName,
                             DateTime leaseStart, DateTime leaseEnd,
                             decimal depositPaid, bool isRenewable = true)
    {
        if (!IsAvailable() && StatusInfo.Status != "Reserved")
        {
            throw new InvalidOperationException($"Apartment '{UnitNumber}' is not available for lease.");
        }

        LeaseInfo.AssignTenant(tenantId: tenantId, tenantName: tenantName, leaseStart: leaseStart, leaseEnd: leaseEnd, depositPaid: depositPaid, isRenewable: isRenewable);


        UpdateStatus("Occupied");
    }

    public void TerminateLease()
    {
        if (StatusInfo.Status != "Occupied")
        {
            throw new InvalidOperationException($"Apartment '{UnitNumber}' has no active lease to terminate.");
        }

        LeaseInfo.TerminateLease();

        MarkAsAvailable();
    }

    public void RenewLease(DateTime newEndDate)
    {
        if (StatusInfo.Status != "Occupied")
        {
            throw new InvalidOperationException($"Apartment '{UnitNumber}' has no active lease to renew.");
        }

        LeaseInfo.RenewLease(newEndDate);
    }

    public bool HasActiveLease()
    {
        return StatusInfo.Status == "Occupied" && LeaseInfo.HasActiveLease();
    }

    public int? GetRemainingLeaseDays()
    {
        return LeaseInfo.GetRemainingLeaseDays();
    }

    public bool IsLeaseExpiringSoon(int withinDays = 30)
    {
        return LeaseInfo.IsLeaseExpiringSoon(withinDays);
    }

    public void ScheduleMaintenance(string description,
                                    string priority,
                                    DateTime startDate,
                                    DateTime? expectedEndDate = null)
    {
        if (StatusInfo.Status == "Occupied" && priority != "Emergency")
        {
            throw new InvalidOperationException(
                "Cannot schedule non-emergency maintenance while apartment is occupied.");
        }

        MaintenanceInfo.ScheduleMaintenance(description, priority, startDate, expectedEndDate);

        UpdateStatus("UnderMaintenance");
    }

    public void CompleteMaintenance()
    {

        MaintenanceInfo.CompleteMaintenance();

        MarkAsAvailable();
    }

    public bool IsMaintenanceOverdue()
    {
        return MaintenanceInfo.IsMaintenanceOverdue();
    }

    public int? GetMaintenanceDurationDays()
    {
        return MaintenanceInfo.GetMaintenanceDurationDays();
    }

    public bool NeedsRoutineMaintenance(int intervalDays = 180)
    {
        return MaintenanceInfo.NeedsRoutineMaintenance(intervalDays);
    }

    public double GetAreaSqFeet()
    {
        return PhysicalSpecInfo.GetAreaSqFeet();
    }

    public bool CanAccommodate(int numberOfPeople)
    {
        return PhysicalSpecInfo.CanAccommodate(numberOfPeople);
    }

    public double GetRentPerSqMeter()
    {
        return PhysicalSpecInfo.GetRentPerSqMeter(PricingInfo.GetEffectiveRent());
    }

    public List<string> GetAmenityList()
    {
        return AmenitiesInfo.GetAmenityList();
    }

    public int GetAmenityCount()
    {
        return GetAmenityList().Count;
    }

    public bool MeetsRequirements(bool needsPets = false, bool needsParking = false, bool needsWasher = false)

    {
        return (!needsPets || AmenitiesInfo.IsPetFriendly) && (!needsParking || AmenitiesInfo.HasParking) && (!needsWasher || AmenitiesInfo.HasWasherDryer);
    }

    public string GetDescription()
    {
        return $"Unit {UnitNumber} | Floor {Floor} | " +
               $"{PhysicalSpecInfo.NumberOfRooms} bed / {PhysicalSpecInfo.NumberOfBathrooms} bath | " +
               $"{PhysicalSpecInfo.AreaSqMeters} m² | " +
               $"{(AmenitiesInfo.IsFurnished ? "Furnished" : "Unfurnished")} | " +
               $"{PricingInfo.GetEffectiveRent():C}/mo | " +
               $"Amenities: {GetAmenityCount()} | " +
               $"{StatusInfo.Status}";
    }

    public override string ToString()
    {
        return GetDescription();
    }

    public decimal GetEffectiveRent()
    {
        return PricingInfo.GetEffectiveRent();
    }

    public void ApplyDiscount(decimal discountRent, DateTime expiresOn)
    {
        PricingInfo.ApplyDiscount(discountRent, expiresOn);
    }

    public decimal GetTotalMoveInCost()
    {
        return PricingInfo.GetTotalMoveInCost();
    }
}