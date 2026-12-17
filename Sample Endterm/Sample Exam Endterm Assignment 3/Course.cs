// Do not modify this file

class Course
{
    public string Code { get; set; }
    public string Name { get; set; }
    public int Credits { get; set; }
    public int Capacity { get; set; }

    public Course(string courseCode, string title, int credits, int capacity)
    {
        Code = courseCode;
        Name = title;
        Credits = credits;
        Capacity = capacity;
    }

    public override string ToString()
    {
        return $"{Code} - {Name} ({Credits} ECTS, Capacity {Capacity})";
    }
}