public class User
{
    public string Name { get; set; }
    public Role Role { get; set; }
    public bool IsActive { get; set; }
    public List<string> ActivityLog { get; set; } = [];

    public User(string name, Role role)
    {
        Name = name;
        Role = role;
        IsActive = true;
    }

    public void DeactivateUser(Action<User> afterDeactivation)
    {
        if (IsActive)
        {
            IsActive = false;
            afterDeactivation(this);
        }
    }
}