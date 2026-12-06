UserService.CreateUser("Issam A.", "+1 (234) 567-8901", "issam@localhost");

public class UserService
{
    public static void CreateUser(string name, string phone, string email)
    {
        // Save user (feature requirement)
        DbContext.SaveUser(name, phone, email);
    }
}
class DbContext
{
    public static void SaveUser(string name, string phone, string email)
    {
        // saving logic
        Console.WriteLine($"user: '{name}' with email: '{email}' and phone: {phone} saved successfully");
    }
}