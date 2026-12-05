class MaintenanceInfo
{
    public bool IsUnderMaintenance { get; set; }
    public string? MaintenanceDescription { get; set; }
    public string? MaintenancePriority { get; set; } // Low, Medium, High, Emergency
    public DateTime? MaintenanceStartDate { get; set; }
    public DateTime? MaintenanceEndDate { get; set; }
    public int MaintenanceCount { get; set; }
    public DateTime? LastMaintenanceDate { get; set; }


    //  Maintenance Behaviors 

    public void ScheduleMaintenance(string description,
                                    string priority,
                                    DateTime startDate,
                                    DateTime? expectedEndDate = null)
    {
        IsUnderMaintenance = true;
        MaintenanceDescription = description;
        MaintenancePriority = priority;
        MaintenanceStartDate = startDate;
        MaintenanceEndDate = expectedEndDate;
    }

    public void CompleteMaintenance()
    {
        if (!IsUnderMaintenance)
        {
            throw new InvalidOperationException($"Apartment has no active maintenance to complete.");
        }

        IsUnderMaintenance = false;
        MaintenanceDescription = null;
        MaintenanceEndDate = DateTime.UtcNow;
        LastMaintenanceDate = DateTime.UtcNow;
        MaintenanceCount++;

    }

    public bool IsMaintenanceOverdue()
    {
        return IsUnderMaintenance &&
               MaintenanceEndDate.HasValue &&
               MaintenanceEndDate.Value < DateTime.UtcNow;
    }

    public int? GetMaintenanceDurationDays()
    {
        return MaintenanceStartDate.HasValue
               ? (int?)(DateTime.UtcNow - MaintenanceStartDate.Value).TotalDays
               : null;
    }

    public bool NeedsRoutineMaintenance(int intervalDays = 180)
    {
        return !IsUnderMaintenance &&
                LastMaintenanceDate.HasValue &&
                (DateTime.UtcNow - LastMaintenanceDate.Value).TotalDays >= intervalDays;
    }
}