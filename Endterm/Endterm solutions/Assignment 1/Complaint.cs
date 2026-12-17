// Do not modify this file

class Complaint
{
    public string Message { get; set; }
    public Priority Priority { get; set; }

    public Complaint(string message, Priority priority)
    {
        Message = message;
        Priority = priority;
    }

    public override string ToString() => $"{Message} (Priority: {Priority})";
}