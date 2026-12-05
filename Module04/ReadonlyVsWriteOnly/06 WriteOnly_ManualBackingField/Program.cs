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
            _password = value;
        }
    }

    // Internal read allowed
    public bool HasPassword()
    {
        return !string.IsNullOrEmpty(_password);
    }
}