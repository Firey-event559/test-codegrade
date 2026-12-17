public static class UserManagement
{  
    public static Func<string, string> GetEmailGenerator(Func<string, string> nameFormatter)
    {
        return name => nameFormatter(name) + "@company.com";
    }
    
    public static List<string> GetActiveUserNames(List<User> users)
    {
        return users
            .Where(user => user.IsActive)
            .Select(user => user.Name)
            .OrderBy(_ => _)
            .ToList();
    }

    public static List<string> GetUniqueNames(List<User> usersA, List<User> usersB)
    {
        return usersA
            .Select(user => user.Name)
            .Union(usersB.Select(user => user.Name))
            .OrderByDescending(_ => _)
            .ToList();
    }

    public static void GroupByRole(List<User> users)
    {
        var grouped = users.GroupBy(user => user.Role);
        foreach(var group in grouped)
        {
            Console.WriteLine($"Role: {group.Key}");
            foreach (var user in group)
            {
                Console.WriteLine(user.Name);
            }
            Console.WriteLine();
        }
    }
}