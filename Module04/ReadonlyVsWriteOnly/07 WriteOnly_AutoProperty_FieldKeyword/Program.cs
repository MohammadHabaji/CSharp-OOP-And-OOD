var user = new User();
user.Password = "StrongOne";
// Console.WriteLine(user.Password); // ❌ compile error

class User
{
    public string? Password
    {
        set
        {
            field = value;
        }
    }
}