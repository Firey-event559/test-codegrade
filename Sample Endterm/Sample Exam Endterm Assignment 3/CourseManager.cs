static class CourseManager
{
    public static readonly List<Course> Courses =
    [
        new("MATH101", "Mathematics I", 5, 30),
        new("PHYS201", "Physics II", 4, 25),
        new("CHEM101", "Chemistry Basics", 3, 20),
        new("BIO202", "Biology Advanced", 4, 15),
        new("CS101", "Introduction to Computer Science", 5, 40),
        new("CS202", "Data Structures", 6, 35),
        new("HIST110", "World History", 3, 50),
        new("ENG210", "Academic Writing", 2, 45)
    ];

    public static void AddCourse(Course newCourse)
    {
        if (newCourse == null) { return; }
        if (Courses.FirstOrDefault(c => c.Code == newCourse.Code) != null) { return; }
        Courses.Add(newCourse);
    }

    public static List<string> GetOverlappingCourseCodes(List<Course> otherCourses)
    {
        return Courses.Select(c => c.Code)
        .Intersect(otherCourses.Select(oc => oc.Code))
        .OrderBy(code => code)
        .ToList();
    }

    public static List<Course> OrderCoursesByCreditsAndCapacity()
    {
        return Courses.OrderBy(c => c.Credits)
        .ThenByDescending(c => c.Capacity)
        .ToList();
    }

    public static void PrintCourses()
    {
        var CourseCredit = Courses.GroupBy(c => c.Credits)
        .OrderBy(g => g.Key);

        foreach (var group in CourseCredit)
        {
            Console.WriteLine($"Courses with {group.Key} credits:");

            foreach (Course course in group)
            {
                Console.WriteLine($"{course}");
            }

            Console.WriteLine();
        }
    }
}