class AmenitiesInfo
{
    // Amenities 

    public bool HasAirConditioning { get; set; }
    public bool HasHeating { get; set; }
    public bool HasWasherDryer { get; set; }
    public bool HasDishwasher { get; set; }
    public bool HasElevatorAccess { get; set; }
    public bool HasStorageUnit { get; set; }
    public bool IsPetFriendly { get; set; }
    public bool IsSmokingAllowed { get; set; }
    public bool IsFurnished { get; set; }
    public bool HasBalcony { get; set; }
    public bool HasParking { get; set; }

    public List<string> GetAmenityList()
    {
        var list = new List<string>();
        if (HasAirConditioning) list.Add("Air Conditioning");
        if (HasHeating) list.Add("Heating");
        if (HasWasherDryer) list.Add("Washer / Dryer");
        if (HasDishwasher) list.Add("Dishwasher");
        if (HasElevatorAccess) list.Add("Elevator Access");
        if (HasStorageUnit) list.Add("Storage Unit");
        if (IsPetFriendly) list.Add("Pet Friendly");
        if (HasBalcony) list.Add("Balcony");
        if (HasParking) list.Add("Parking");
        if (IsSmokingAllowed) list.Add("Smoking Allowed");
        return list;
    }

}