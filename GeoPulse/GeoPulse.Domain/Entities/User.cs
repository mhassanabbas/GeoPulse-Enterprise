using GeoPulse.Domain.Common;

namespace GeoPulse.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string Role { get; private set; } = "Analyst";

    private User() { }

    public User(string fullName, string email, string role = "Analyst")
    {
        FullName = fullName;
        Email = email;
        Role = role;
    }
}