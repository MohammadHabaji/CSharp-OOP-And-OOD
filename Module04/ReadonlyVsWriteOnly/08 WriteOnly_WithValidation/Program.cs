var user = new User();
user.Password = "StrongOne";
// Console.WriteLine(user.Password); // ❌ compile error

class User
{
    private string? _password;

    public string? Password
    {
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Password cannot be empty");

            if (value.Length < 8)
                throw new ArgumentException("Password must be at least 8 characters");

            _password = value;
        }
    }
}
