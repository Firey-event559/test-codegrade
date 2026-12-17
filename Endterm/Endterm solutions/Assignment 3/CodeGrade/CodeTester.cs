// Do not modify this file

static class CodeTester
{
    static void Main(string[] args)
    {
        switch (args[0])
        {
            case "DeactivateUser": TestDeactivateUser(); return;
            case "EmailGen": TestGetEmailGenerator(); return;
            case "ActiveUsers": TestGetActiveUserNames(); return;
            case "UniqueNames": TestGetUniqueNames(); return;
            case "GroupByRole": TestGroupByRole(); return;
            default: throw new ArgumentOutOfRangeException($"{args[0]}", $"Unexpected args value: {args[0]}");
        }
    }

    public static void TestDeactivateUser()
    {
        static void RunDeactivateUserTest(
            string title,
            User? user,
            Action<User> afterDeactivation,
            Func<User, string> formatter)
        {
            Console.WriteLine(title);

            if (user == null)
            {
                Console.WriteLine("User could not be created.\n");
                return;
            }

            Console.WriteLine($"Before: {formatter(user)}");

            try
            {
                ((dynamic)user).DeactivateUser(afterDeactivation);
            }
            catch
            {
                Console.WriteLine("Method 'DeactivateUser' is missing or not implemented correctly.\n");
                return;
            }

            Console.WriteLine($"After: {formatter(user)}");
            Console.WriteLine();
        }

        RunDeactivateUserTest(
            "=== Test 1: Update Name ===",
            TryCreateUser("Alice", Role.Admin),
            u => u.Name += " INACTIVE",
            u => $"Name = {u.Name}, status: {u.IsActive}"
        );

        RunDeactivateUserTest(
            "=== Test 2: Update ActivityLog===",
            TryCreateUser("Bob", Role.User),
            u => u.ActivityLog.Add("Deactivated"),
            u => $"Name = {u.Name}, IsActive = {u.IsActive}, last log entry = {u.ActivityLog.LastOrDefault() ?? "Empty"}"
        );

        RunDeactivateUserTest(
            "=== Test 3: Update Multiple Properties ===",
            TryCreateUser("Charlie", Role.Customer),
            u =>
            {
                u.Name += " Deactivated";
                u.Role = Role.Guest;
            },
            u => $"Name = {u.Name}, IsActive = {u.IsActive}, Role = {u.Role}"
        );

        RunDeactivateUserTest(
            "=== Test 4: Update with Complex Logic ===",
            TryCreateUser("Diana", Role.Admin),
            u =>
            {
                u.Name += " INACTIVE";
                if (u.Role == Role.Admin)
                {
                    u.Role = Role.Staff;
                    u.ActivityLog.Add("Privileges revoked");
                }
            },
            u => $"Name = {u.Name}, IsActive = {u.IsActive}, Role = {u.Role}, last log entry = {u.ActivityLog.LastOrDefault() ?? "Empty"}"
        );

        RunDeactivateUserTest(
            "=== Test 5: Do not deactivate ===",
            TryCreateUser("Alice", Role.Admin, false),
            u => u.Name += " INACTIVE",
            u => $"Name = {u.Name}, status: {u.IsActive}"
        );
    }

    public static void TestGetEmailGenerator()
    {
        static void RunEmailTest(string title, object formatter, string[] testNames)
        {
            Console.WriteLine(title);

            // Use 'dynamic' so that the program still compiles
            // if the student didn't get the type right
            dynamic generator = UserManagement.GetEmailGenerator((dynamic)formatter);

            foreach (var name in testNames)
            {
                try
                {
                    string email = generator(name);
                    Console.WriteLine($"Email for '{name}': {email}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error for '{name}': {ex.Message}");
                }
            }

            Console.WriteLine();
        }

        RunEmailTest(
            "=== Test 1: Simple Name Formatter ===",
            (Func<string, string>)(name => name),
            ["Alice", "Bob"]
        );

        RunEmailTest(
            "=== Test 2: Uppercase Name Formatter ===",
            (Func<string, string>)(name => name.ToUpper()),
            ["alice", "bob"]
        );

        RunEmailTest(
            "=== Test 3: Lowercase Name Formatter ===",
            (Func<string, string>)(name => name.ToLower()),
            ["Alice", "BOB"]
        );

        RunEmailTest(
            "=== Test 4: Complex Formatter ===",
            (Func<string, string>)(name => name.Replace(" ", ".").ToLower()),
            ["John Doe", "Jane Smith"]
        );
    }

    public static void TestGetActiveUserNames()
    {
        static void RunScenario(string title, List<User> users)
        {
            Console.WriteLine(title);

            var activeNames = UserManagement.GetActiveUserNames(users);
            PrintUsers(activeNames);

            Console.WriteLine();
        }

        RunScenario(
            "=== Test 1 ===",
            [
                new("Alice", Role.Admin) { IsActive = true },
                new("Bob", Role.User) { IsActive = false },
                new("Charlie", Role.User) { IsActive = true },
                new("Diana", Role.Guest) { IsActive = true }
            ]);

        RunScenario(
            "=== Test 2 ===",
            [
                new("Alice", Role.Admin) { IsActive = false },
                new("Bob", Role.User) { IsActive = true },
                new("Charlie", Role.User) { IsActive = true },
                new("Diana", Role.Guest) { IsActive = true },
                new("Eve", Role.User) { IsActive = false },
                new("Frank", Role.User) { IsActive = true },
                new("Grace", Role.Admin) { IsActive = false },
            ]);

        RunScenario(
            "=== Test 3 ===",
            [
                new("Hank", Role.Guest) { IsActive = true },
                new("Iris", Role.Guest) { IsActive = true },
                new("Jack", Role.User) { IsActive = true }
            ]);

        RunScenario(
            "=== Test 4 ===",
            [
                new("Hank", Role.Guest) { IsActive = false },
                new("Iris", Role.Guest) { IsActive = false },
                new("Jack", Role.User) { IsActive = false }
            ]);
    }

    public static void TestGetUniqueNames()
    {
        static void RunScenario(string title, List<User> usersA, List<User> usersB)
        {
            Console.WriteLine(title);

            var uniqueNames = UserManagement.GetUniqueNames(usersA, usersB);
            PrintUsers(uniqueNames);

            Console.WriteLine();
        }

        RunScenario(
            "=== Test 1: Partial overlap ===",
            [
                new("Alice", Role.Admin),
                new("Bob", Role.User),
            ],
            [
                new("Charlie", Role.Guest),
                new("Bob", Role.User),
            ]);

        RunScenario(
            "=== Test 2: Larger overlap ===",
            [
                new("Bob", Role.User),
                new("Grace", Role.Admin),
                new("Charlie", Role.Guest),
                new("Alice", Role.Admin),
                new("Frank", Role.User),
            ],
            [
                new("Iris", Role.Guest),
                new("Charlie", Role.Guest),
                new("Grace", Role.Guest),
                new("Bob", Role.User),
                new("Eve", Role.User),
                new("Hank", Role.User),
                new("Alice", Role.Admin),
            ]);

        RunScenario(
            "=== Test 3: Complete overlap ===",
            [
                new("Alice", Role.Admin),
                new("Charlie", Role.Guest),
                new("Bob", Role.User),
                new("Diana", Role.User),
            ],
            [
                new("Diana", Role.User),
                new("Alice", Role.Admin),
                new("Charlie", Role.Guest),
                new("Bob", Role.User),
            ]);
    }

    public static void TestGroupByRole()
    {
        static void RunScenario(string title, List<User> users)
        {
            Console.WriteLine(title);
            UserManagement.GroupByRole(users);
            Console.WriteLine();
        }

        RunScenario(
            "=== Test 1 ===",
            [
                new("Alice", Role.Admin),
                new("Bob", Role.Guest),
                new("Charlie", Role.Admin),
                new("Diana", Role.User),
                new("Eve", Role.Guest)
            ]);

        RunScenario(
            "=== Test 2 ===",
            [
                new("Alice", Role.Admin),
                new("Bob", Role.Guest),
                new("Charlie", Role.Admin),
                new("Diana", Role.User),
                new("Eve", Role.Guest),
                new("Frank", Role.User),
                new("Grace", Role.User),
                new("Hank", Role.Guest),
                new("Iris", Role.Admin)
            ]);

        RunScenario(
            "=== Test 3 ===",
            [
                new("Diana", Role.Admin),
                new("Alice", Role.Finance),
                new("Bob", Role.Manager),
                new("Charlie", Role.Staff),
                new("Eve", Role.Staff),
                new("Frank", Role.Finance)
            ]);
    }

    // Helper methods

    private static User? TryCreateUser(string name, Role role, bool isActive = true)
    {
        try
        {
            return new User(name, role) { IsActive = isActive, ActivityLog = ["User created"] };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not create user '{name}': {ex.Message}");
            return null;
        }
    }

    private static void PrintUsers(List<string> users)
    {
        if (users == null || users.Count == 0)
        {
            Console.WriteLine("No users");
            return;
        }

        users.ForEach(Console.WriteLine);
    }
}