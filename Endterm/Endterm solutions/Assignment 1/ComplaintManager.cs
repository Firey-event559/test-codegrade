static class ComplaintManager
{
    private static readonly Queue<Complaint> _complaints = [];
    private static readonly Stack<Complaint> _complaintHistory = [];

    public static void Add(Complaint complaint)
    {
        if (complaint.Priority >= Priority.High)
        {
            Handle(complaint); // Handle high-priority complaints immediately
            return;
        }

        _complaints.Enqueue(complaint);
    }

    public static void PrintAll()
    {
        Console.WriteLine($"{_complaints.Count} complaints:");
        foreach (Complaint c in _complaints)
        {
            Console.WriteLine($" - {c}");
        }
    }

    public static void HandleNext()
    {
        if (_complaints.Count == 0)
        {
            Console.WriteLine("None");
            return;
        }

        Handle(_complaints.Dequeue());
    }

    private static void Handle(Complaint complaint)
    {
        Console.WriteLine($"Handling '{complaint.Message}'");
        _complaintHistory.Push(complaint);
    }

    public static void Undo()
    {
        if (_complaintHistory.Count == 0)
        {
            Console.WriteLine("Nothing to undo");
            return;
        }

        var complaint = _complaintHistory.Pop();
        _complaints.Enqueue(complaint);
        Console.WriteLine($"Undo complaint: {complaint.Message}");
    }
}