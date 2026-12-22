// ✅ Invalid email is rejected immediately — before it goes anywhere
var shipment = new Shipment("Mohammad H.", new Email("mohammad@email.com"));

SendPackage(shipment);

// ─── No validation needed here anymore ───────────────
void SendPackage(Shipment shipment)
{
    Console.WriteLine("Package sent successfully.");
}

// ─── Email owns its own rules ────────────────────────
class Email
{
    public string Value { get; }
    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
            throw new ArgumentException($"Invalid email: {value}");

        Value = value;
    }
}

// ─── Model ───────────────────────────────────────────
class Shipment
{
    public string CustomerName { get; }
    public Email Email { get; }
    public Shipment(string customerName, Email email)
    {
        CustomerName = customerName;
        Email = email;
    }
}

