class PhysicalSpecInfo
{
    public double AreaSqMeters { get; set; }
    public int NumberOfRooms { get; set; }
    public int NumberOfBathrooms { get; set; }
    public int MaxOccupancy { get; set; }

    //  Physical Specs Behaviors 

    public double GetAreaSqFeet()
    {
        return AreaSqMeters * 10.7639;
    }

    public bool CanAccommodate(int numberOfPeople)
    {
        return MaxOccupancy > 0 && numberOfPeople <= MaxOccupancy;
    }

    public double GetRentPerSqMeter(decimal effectiveRent)
    {
        return AreaSqMeters > 0
               ? (double)(effectiveRent / (decimal)AreaSqMeters)
               : 0;
    }

}