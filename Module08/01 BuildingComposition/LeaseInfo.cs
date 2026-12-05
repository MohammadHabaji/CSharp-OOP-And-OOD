class LeaseInfo
{
    //  Lease Tracking
    public string? CurrentTenantId { get; set; }
    public string? CurrentTenantName { get; set; }
    public DateTime? LeaseStartDate { get; set; }
    public DateTime? LeaseEndDate { get; set; }
    public decimal? LeaseDepositPaid { get; set; }
    public bool IsLeaseRenewable { get; set; }

    public void AssignTenant(string tenantId, string tenantName, DateTime leaseStart, DateTime leaseEnd, decimal depositPaid, bool isRenewable)
    {
        if (leaseEnd <= leaseStart)
        {
            throw new ArgumentException("Lease end date must be after start date.");
        }

        CurrentTenantId = tenantId;
        CurrentTenantName = tenantName;
        LeaseStartDate = leaseStart;
        LeaseEndDate = leaseEnd;
        LeaseDepositPaid = depositPaid;
        IsLeaseRenewable = isRenewable;
    }

    public void TerminateLease()
    {
        CurrentTenantId = null;
        CurrentTenantName = null;
        LeaseStartDate = null;
        LeaseEndDate = null;
        LeaseDepositPaid = null;
        IsLeaseRenewable = false;
    }

    public void RenewLease(DateTime newEndDate)
    {
        if (!IsLeaseRenewable)
        {
            throw new InvalidOperationException($"Lease for apartment is not renewable");
        }

        if (newEndDate <= LeaseEndDate)
        {
            throw new ArgumentException("New end date must be after the current lease end date.");
        }

        LeaseEndDate = newEndDate;
    }

    public bool IsLeaseExpired()
    {
        return LeaseEndDate.HasValue && LeaseEndDate.Value < DateTime.UtcNow;
    }

    public bool HasActiveLease()
    {
        return CurrentTenantId != null && !IsLeaseExpired();
    }

    public int? GetRemainingLeaseDays()
    {
        return LeaseEndDate.HasValue ? (int?)(LeaseEndDate.Value - DateTime.UtcNow).TotalDays : null;
    }

    public bool IsLeaseExpiringSoon(int withinDays = 30)
    {
        return LeaseEndDate.HasValue &&
                LeaseEndDate.Value > DateTime.UtcNow &&
                (LeaseEndDate.Value - DateTime.UtcNow).TotalDays <= withinDays;
    }
}