// ✅ Clean — one object carries everything
var address = new Address("123 Main St", "Amman", "Jordan", "11180");
var shipment = new Shipment("Mohammad H.", address);

SendPackage(shipment);

// ─── Main Flow ───────────────────────────────────────
void SendPackage(Shipment shipment)
{
    Console.WriteLine("Sending package to:");
    PrintLabel(shipment);
    SaveShipment(shipment);
}

void PrintLabel(Shipment shipment)
{
    Console.WriteLine("----------------------------------------");
    Console.WriteLine($"  To : {shipment.CustomerName}");
    Console.WriteLine($"  {shipment.Address.Street}");
    Console.WriteLine($"  {shipment.Address.City}, {shipment.Address.Country} {shipment.Address.ZipCode}");
    Console.WriteLine("----------------------------------------");
}

void SaveShipment(Shipment shipment)
{
    Console.WriteLine(
        $"Saved: {shipment.CustomerName} | " +
        $"{shipment.Address.Street}, " +
        $"{shipment.Address.City}, " +
        $"{shipment.Address.Country} " +
        $"{shipment.Address.ZipCode}"
    );
}


// ─── Shipment — groups customer with address ─────────
class Address
{
    public string Street { get; }
    public string City { get; }
    public string Country { get; }
    public string ZipCode { get; }
    public Address(string street, string city, string country, string zipCode)
    {
        Street = street;
        City = city;
        Country = country;
        ZipCode = zipCode;
    }
}

class Shipment
{
    public string CustomerName { get; }
    public Address Address { get; }
    public Shipment(string customerName, Address address)
    {
        CustomerName = customerName;
        Address = address;
    }
}
