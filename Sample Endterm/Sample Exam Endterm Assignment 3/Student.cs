// Do not modify this file

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int StartYear { get; set; }
    public readonly List<string> CompletedCourses;

    public Student(int id, string name, int startYear)
        : this(id, name, startYear, []) { }
    public Student(int id, string name, int startYear, List<string> completedCourses)
    {
        Id = id;
        Name = name;
        StartYear = startYear;
        CompletedCourses = completedCourses;
    }
}