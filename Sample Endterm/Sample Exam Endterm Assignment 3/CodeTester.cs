// Do not modify this file

static class CodeTester
{
    static void Main(string[] args)
    {
        switch (args[0])
        {
            case "Filter": TestFilterStudents(); return;
            case "ForEach": TestForEachStudent(); return;
            case "HasCompleted": TestHasCompletedCourse(); return;
            case "Overlap": TestGetOverlappingCourseCodes(); return;
            case "Order": TestOrderCourses(); return;
            case "PrintCourses": TestPrintCourses(); return;
            default: throw new ArgumentOutOfRangeException($"{args[0]}", $"Unexpected args value: {args[0]}");
        }
    }

    // StudentManager tests

    public static void TestFilterStudents()
    {
        // Test 1
        Console.WriteLine("Test 1: Students starting in 2022");
        var students2022 = StudentManager.FilterStudents(s => s.StartYear == 2022);
        foreach (var student in students2022)
        {
            Console.WriteLine(student.Name); // Expected: Alice, Ethan
        }

        StudentManager.AddStudent(new Student(100, "George", 2021, ["ENG210"]));
        StudentManager.AddStudent(new Student(101, "Hannah", 2023, ["CS101"]));
        StudentManager.AddStudent(new Student(102, "Ivan", 2021, ["PHYS201", "MATH101"]));

        // Test 2
        Console.WriteLine("\nTest 2: Students starting in 2021");        

        var students2021 = StudentManager.FilterStudents(s => s.StartYear == 2021);
        foreach (var student in students2021)
        {
            Console.WriteLine(student.Name); // Expected: Bob, Fiona, George, Ivan
        }

        // Test 3
        Console.WriteLine("\nTest 3: Students who have completed course MATH101");
        var StudentsCompletedCourse = StudentManager.FilterStudents(s => s.CompletedCourses.Contains("MATH101"));
        foreach (var student in StudentsCompletedCourse)
        {
            Console.WriteLine(student.Name); // Expected: Alice, Diana, Fiona
        }

        // Test 4
        Console.WriteLine("\nTest 4: Students who have completed at least 3 courses");
        var StudentsWith3Courses = StudentManager.FilterStudents(s => s.CompletedCourses.Count >= 3);
        foreach (var student in StudentsWith3Courses)
        {
            Console.WriteLine(student.Name); // Expected: Bob, Diana, Fiona
        }
    }

    public static void TestForEachStudent()
    {
        // Test 1
        Console.WriteLine("Test 1: Print all student names");
        StudentManager.ForEachStudent(
            (Action<Student>)(s => Console.WriteLine(s.Name))
        );        // Expected: Alice, Bob, Charlie, Diana, Ethan, Fiona

        // Test 2
        Console.WriteLine("\nTest 2: Print student name and number of completed courses");
        StudentManager.ForEachStudent((Action<Student>)(s =>
            Console.WriteLine($"{s.Name}: {s.CompletedCourses.Count} completed course(s)")
        ));

        StudentManager.AddStudent(new Student(100, "George", 2021, ["ENG210"]));
        StudentManager.AddStudent(new Student(101, "Hannah", 2023, ["CS101"]));
        StudentManager.AddStudent(new Student(102, "Ivan", 2021, ["PHYS201", "MATH101"]));

        // Test 3
        Console.WriteLine("\nTest 3: Collect students starting before 2022");
        List<Student> earlyStarters = [];
        StudentManager.ForEachStudent((Action<Student>)(s =>
        {
            if (s.StartYear < 2022)
                earlyStarters.Add(s);
        }));

        foreach (var student in earlyStarters)
        {
            Console.WriteLine(student.Name); // Expected: Bob, Diana, Fiona, plus George/Ivan if added earlier
        }
    }

    public static void TestHasCompletedCourse()
    {
        object result = StudentManager.HasCompletedCourse("Test");

        if (result == null)
        {
            Console.WriteLine("Not yet implemented.");
            return;
        }

        Action<string, string> printHasCompleted = (studentName, courseName) =>
        {
            var check = (Func<string, bool>)StudentManager.HasCompletedCourse(studentName);
            Console.WriteLine($"{studentName} has completed {courseName}: {check(courseName)}");
        };

        string studentName = "Alice";
        foreach (string courseName in new[] { "MATH101", "CS101", "PHYS201" })
        {
            printHasCompleted(studentName, courseName);
        }

        Console.WriteLine();

        studentName = "Bob";
        foreach (string courseName in new[] { "BIO202", "CS101", "CS202", "ENG210" })
        {
            printHasCompleted(studentName, courseName);
        }

        Console.WriteLine();

        studentName = "Charlie";
        foreach (string courseName in new[] { "CHEM101", "CS101", "CS202" })
        {
            printHasCompleted(studentName, courseName);
        }

        Console.WriteLine();

        studentName = "Unknown student";
        foreach (string courseName in new[] { "ENG210", "HIST110", "CS101", "CS202" })
        {
            printHasCompleted(studentName, courseName);
        }
    }


    // CourseManager tests

    public static void TestGetOverlappingCourseCodes()
    {
        Action<List<string>> printOverlaps = overlaps =>
        {
            if (overlaps.Count == 0)
                Console.WriteLine("No overlapping course codes found.");
            else
                overlaps.ForEach(Console.WriteLine);
        };

        Console.WriteLine("Test 1: Overlaps with default CourseManager.Courses");

        List<Course> input1 =
        [
            new("MATH101", "Mathematics I (Copy)", 5, 10),
            new("PHYS201", "Physics II (Copy)", 4, 10),
            new("NONEXIST", "Nonexistent Course", 1, 1)
        ];

        printOverlaps(CourseManager.GetOverlappingCourseCodes(input1));

        Console.WriteLine("\nTest 2: No overlaps");

        List<Course> input2 =
        [
            new("ABC123", "Made-up A", 3, 10),
            new("DEF456", "Made-up B", 4, 20)
        ];

        printOverlaps(CourseManager.GetOverlappingCourseCodes(input2));

        Console.WriteLine("\nTest 3: All courses overlap");

        List<Course> input3 =
        [
            new("MATH101", "Mathematics Copy", 5, 1),
            new("PHYS201", "Physics Copy", 4, 1),
            new("CHEM101", "Chem Copy", 3, 1),
            new("BIO202", "Bio Copy", 4, 1),
            new("CS101", "CS Copy", 5, 1),
            new("CS202", "Algo Copy", 6, 1),
            new("HIST110", "Hist Copy", 3, 1),
            new("ENG210", "Eng Copy", 2, 1)
        ];

        printOverlaps(CourseManager.GetOverlappingCourseCodes(input3));

        Console.WriteLine("\nTest 4: Empty input list");

        List<Course> emptyList = [];
        printOverlaps(CourseManager.GetOverlappingCourseCodes(emptyList));
    }

    public static void TestOrderCourses()
    {
        // Test 1
        Console.WriteLine("Test 1 (default dataset)");
        var orderedCourses = CourseManager.OrderCoursesByCreditsAndCapacity();
        foreach (var course in orderedCourses)
        {
            Console.WriteLine(course);
        }

        // Test 2
        Console.WriteLine("\nTest 2");
        CourseManager.Courses.Clear();
        List<Course> newCourses1 = [
            new("X1", "Test Course A", 3, 10),
            new("X2", "Test Course B", 3, 40),
            new("X3", "Test Course C", 2, 25),
            new("X4", "Test Course D", 3, 35),
            new("X5", "Test Course E", 2, 25),
        ];
        newCourses1.ForEach(CourseManager.AddCourse);

        var tieOrdered = CourseManager.OrderCoursesByCreditsAndCapacity();
        foreach (var course in tieOrdered)
        {
            Console.WriteLine(course);
        }

        // Test 3
        Console.WriteLine("\nTest 3");
        CourseManager.Courses.Clear();
        List<Course> newCourses2 = [
            new("X1", "Test Course A", 2, 10),
            new("X2", "Test Course B", 4, 40),
            new("X3", "Test Course C", 3, 25),
            new("X4", "Test Course D", 3, 35),
            new("X5", "Test Course E", 2, 25),
        ];
        newCourses2.ForEach(CourseManager.AddCourse);
        Course singleCourse = new("Y1", "Lone Course", 5, 20);
        CourseManager.AddCourse(singleCourse);
        var singleOrdered = CourseManager.OrderCoursesByCreditsAndCapacity();
        foreach (var course in singleOrdered)
        {
            Console.WriteLine(course);
        }
    }

    public static void TestPrintCourses()
    {
        // Test 1
        Console.WriteLine("Test 1: Default dataset (grouped by credits)");
        CourseManager.PrintCourses();
        // Expected: groups for 2, 3, 4, 5, 6 credits

        // Test 2
        Console.WriteLine("\nTest 2: Added courses with credits = 4 and 5");
        CourseManager.Courses.Add(new Course("NEW1", "New Biology", 4, 10));
        CourseManager.Courses.Add(new Course("NEW2", "New Algorithms", 5, 50));
        CourseManager.PrintCourses();
        // Expected: "4 credits" group should now include PHYS201, BIO202, NEW1
        // "5 credits" group should now include MATH101, CS101, NEW2

        // Test 3
        Console.WriteLine("\nTest 3: Custom dataset where all courses have 3 credits");
        List<Course> customCourses =
        [
            new("C1", "Alpha", 3, 10),
            new("C2", "Beta", 3, 20),
            new("C3", "Gamma", 3, 30)
        ];
        foreach (var group in customCourses.GroupBy(c => c.Credits))
        {
            Console.WriteLine($"Courses with {group.Key} credits:");
            foreach (var c in group)
            {
                Console.WriteLine($" - {c}");
            }
        }
        // Expected: Only one group (3 credits) with Alpha, Beta, Gamma

        // Test 4: Empty course list
        Console.WriteLine("\nTest 4: Empty course list (no output expected)");
        List<Course> emptyCourses = [];
        foreach (var group in emptyCourses.GroupBy(c => c.Credits))
        {
            Console.WriteLine($"Courses with {group.Key} credits: (should not print)");
        }
    }
}