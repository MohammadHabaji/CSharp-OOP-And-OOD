class StatusInfo
{
    public string? Status { get; set; } // Available, Occupied, UnderMaintenance, Reserved
    public DateTime? AvailableFrom { get; set; }
    public DateTime? LastStatusChanged { get; set; }


    public bool IsAvailable()
    {
        return Status == "Available";
    }
    public bool WillBeAvailableBy(DateTime date)
    {
        return IsAvailable() || (AvailableFrom.HasValue && AvailableFrom.Value <= date);
    }

    public void UpdateStatus(string newStatus)
    {
        Status = newStatus;
        LastStatusChanged = DateTime.UtcNow;
    }

    public void MarkAsAvailable(DateTime? availableFrom = null)
    {
        Status = "Available";
        AvailableFrom = availableFrom ?? DateTime.UtcNow;
        LastStatusChanged = DateTime.UtcNow;
    }

    public void MarkAsReserved(DateTime? reservedAt = null)
    {
        if (Status != "Available")
        {
            throw new InvalidOperationException($"Cannot reserve apartment with current status '{Status}'.");
        }

        Status = "Reserved";
        LastStatusChanged = DateTime.UtcNow;
    }

    public void MarkAsUnderMaintenance(DateTime? startedAt = null)
    {
        if (Status == "UnderMaintenance")
        {
            return;
        }

        if (Status == "Reserved")
        {
            throw new InvalidOperationException($"Cannot move apartment to maintenance while reserved.");
        }

        Status = "UnderMaintenance";
        LastStatusChanged = DateTime.UtcNow;
    }

    public void MarkAsOccupied(DateTime? occupiedAt = null)
    {
        if (Status == "Occupied")
        {
            return;
        }


        if (Status != "Reserved")
        {
            throw new InvalidOperationException($"Cannot occupy apartment from status '{Status}'.");
        }

        Status = "Occupied";
        LastStatusChanged = DateTime.UtcNow;
    }

    internal void CancelReservation()
    {
        if (Status != "Reserved")
        {
            throw new InvalidOperationException($"Apartment is not reserved.");
        }

        MarkAsAvailable();
    }

    public string GetStatusSummary()
    {
        return $"{Status}" + (AvailableFrom.HasValue ? $", available from {AvailableFrom.Value:d}" : string.Empty);
    }
}