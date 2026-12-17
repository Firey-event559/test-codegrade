static class StudentManager
{
    public static readonly List<Student> Students =
    [
        new(1, "Alice", 2022, ["MATH101", "CS101"]),
        new(2, "Bob", 2021, ["CS101", "PHYS201", "CS202"]),
        new(3, "Charlie", 2023, ["CHEM101"]),
        new(4, "Diana", 2020, ["MATH101", "BIO202", "HIST110"]),
        new(5, "Ethan", 2022, ["ENG210", "CS101"]),
        new(6, "Fiona", 2021, ["CS202", "MATH101", "PHYS201"])
    ];

    public static void AddStudent(Student newStudent)
    {
        if (newStudent == null) { return; }
        if (Students.FirstOrDefault(c => c.Id == newStudent.Id) != null) { return; }
        Students.Add(newStudent);
    }

    public static List<Student> FilterStudents(Func<Student, bool> predicate) // Replace 'object' with the correct type
    {
        return Students.Where(predicate).ToList();
    }

    public static void ForEachStudent(Action<Student> action) // Replace 'object' with the correct type
    {
        foreach(var student in Students){
            action(student);
        }
    }

    public static Func<string,bool> HasCompletedCourse(string studentName) // Replace 'object' with the correct type
    {
        Student student = Students.FirstOrDefault(s => s.Name == studentName);

        if (student == null)
        {
            return courseCode => false;
        }

        return courseCode => student.CompletedCourses.Contains(courseCode);
    }
}