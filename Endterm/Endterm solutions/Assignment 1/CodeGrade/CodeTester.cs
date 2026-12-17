// Do not modify this file

static class CodeTester
{
    private static readonly Type PriorityType = typeof(Priority);
    private static readonly Type ComplaintManagerType = typeof(ComplaintManager);
    private const string QueueName = "_complaints";
    private const string StackName = "_complaintHistory";

    static void Main(string[] args)
    {
        switch (args[0])
        {
            case "Enum": TestEnum(); return;
            case "Queue": TestQueue(); return;
            case "Stack": TestStack(); return;
            case "Add": TestAdd(); return;
            case "Print": TestPrintAll(); return;
            case "Handle": TestHandleNext(); return;
            case "Undo": TestUndo(); return;
            default: throw new ArgumentOutOfRangeException($"{args[0]}", $"Unexpected args value: {args[0]}");
        }
    }

// Enum
    public static void TestEnum()
    {
        Console.WriteLine($"Checking '{PriorityType.Name}' is implemented correctly...");
        TestUtils.PrintAllEnumValues<Priority>();
    }

// Queue
    public static void TestQueue()
    {
        TestUtils.PrintFieldType(ComplaintManagerType, QueueName);
        TestUtils.PrintIsAccessModFieldCorrect(ComplaintManagerType, QueueName, "Private");
        TestUtils.PrintIsReadOnlyField(ComplaintManagerType, QueueName);
    }

// Stack
    public static void TestStack()
    {
        TestUtils.PrintFieldType(typeof(ComplaintManager), StackName);
        TestUtils.PrintIsAccessModFieldCorrect(typeof(ComplaintManager), StackName, "Private");
        TestUtils.PrintIsReadOnlyField(typeof(ComplaintManager), StackName);
    }

// Add
    public static void TestAdd()
    {
        void RunAddBatch(string title, string description, List<Complaint> complaints)
        {
            Console.WriteLine(title);
            Console.WriteLine(description);

            AddAndReport(complaints);
        }

        void AddAndReport(List<Complaint> complaints)
        {
            foreach (var complaint in complaints)
            {
                Console.WriteLine($" - Adding '{complaint}'");
                ComplaintManager.Add(complaint);
            }

            PrintComplaintsCounts();
            Console.WriteLine();
        }

        // --- Test execution ---

        RunAddBatch(
            "=== Test 1: lower priority complaints ===",
            "Adding lower priority complaints:",
            [
                new("There is garbage", Priority.Low),
                new("There is a smell", Priority.Low),
                new("I don't like my neighbor", Priority.Low),
                new("It is noisy", Priority.Medium),
                new("Missing mail", Priority.Medium),
            ]);

        RunAddBatch(
            "=== Test 2: more lower priority complaints ===",
            "Adding more lower priority complaints:",
            [
                new("People are drinking", Priority.Medium),
                new("There is graffiti on the wall", Priority.Medium),
                new("People are smoking", Priority.Low),
                new("I still don't like my neighbor", Priority.Low),
            ]);

        RunAddBatch(
            "=== Test 3: higher priority complaints ===",
            "Adding higher priority complaints:",
            [
                new("People are fighting", Priority.High),
                new("There is a gas smell", Priority.Critical),
            ]);

        RunAddBatch(
            "=== Test 4: more higher priority complaints ===",
            "Adding more higher priority complaints:",
            [
                new("An electricity cable is faulty", Priority.Critical),
                new("There is a water leak", Priority.High),
                new("Suspicious individual", Priority.High),
            ]);
    }

// PrintAll
    public static void TestPrintAll()
    {
        static void RunPrintBatch(string title, List<Complaint> complaints)
        {
            Console.WriteLine(title);

            AddComplaints(complaints);
            ComplaintManager.PrintAll();
        }

        // --- Test execution ---

        RunPrintBatch(
            $"=== Adding 3 complaints... ===",
            [
                new("There is garbage", Priority.Low),
                new("There is a smell", Priority.Low),
                new("I don't like my neighbor", Priority.Low),
            ]);

        Console.WriteLine();

        RunPrintBatch(
            $"=== Adding 2 more complaints... ===",
            [
                new("It is noisy", Priority.Medium),
                new("Missing mail", Priority.Medium),
            ]);

        Console.WriteLine();

        RunPrintBatch(
            $"=== Adding 4 more complaints... ===",
            [
                new("People are drinking", Priority.Medium),
                new("There is graffiti on the wall", Priority.Medium),
                new("People are smoking", Priority.Low),
                new("I still don't like my neighbor", Priority.Low),
            ]);
    }

// HandleNext
    public static void TestHandleNext()
    {
        static void RunHandleBatch(string title, List<Complaint> complaints)
        {
            Console.WriteLine(title);

            ResetState();
            AddComplaints(complaints);
            for (int i = 0; i < complaints.Count + 1; i++)  // One extra to test empty handling
            {
                ComplaintManager.HandleNext();
                PrintCounts();
            }
        }

        // --- Test data + execution ---

        RunHandleBatch("====== Batch 1 ======", [
            new("There is garbage", Priority.Low),
            new("There is a smell", Priority.Low),
            new("I don't like my neighbor", Priority.Low),
            new("It is noisy", Priority.Medium),
            new("Missing mail", Priority.Medium),
            new("People are drinking", Priority.Medium),
            new("There is graffiti on the wall", Priority.Medium),
            new("People are smoking", Priority.Low),
            new("I still don't like my neighbor", Priority.Low),
        ]);

        Console.WriteLine();

        RunHandleBatch("====== Batch 2 ======", [
            new("People are drinking", Priority.Medium),
            new("I don't like my neighbor", Priority.Low),
            new("There is garbage", Priority.Low),
            new("There is a smell", Priority.Low),
            new("I still don't like my neighbor", Priority.Low),
            new("It is noisy", Priority.Medium),
            new("Missing mail", Priority.Medium),
            new("There is graffiti on the wall", Priority.Medium),
            new("People are smoking", Priority.Low),
        ]);
    }

// Undo
    public static void TestUndo()
    {
        void RunUndoBatch(string title, List<Complaint> complaints, int repeats, int handlesPerCycle)
        {
            Console.WriteLine(title);

            ResetState();
            AddComplaints(complaints);
            ExecuteUndoCycles(repeats, handlesPerCycle);
        }

        void ExecuteUndoCycles(int repeats, int handlesPerCycle)
        {
            for (int i = 0; i < repeats; i++)
            {
                ComplaintManager.Undo();

                for (int j = 0; j < handlesPerCycle; j++)
                {
                    ComplaintManager.HandleNext();
                }

                Console.WriteLine();
            }
        }

        // --- Test execution ---

        RunUndoBatch("=== Batch 1 ===", [
            new("There is garbage", Priority.Low),
            new("There is a smell", Priority.Low),
            new("I don't like my neighbor", Priority.Low),
            new("It is noisy", Priority.Medium),
            new("Missing mail", Priority.Medium),
            new("People are drinking", Priority.Medium),
            new("There is graffiti on the wall", Priority.Medium),
            new("People are smoking", Priority.Low),
            new("I still don't like my neighbor", Priority.Low),
        ], repeats: 3, handlesPerCycle: 4);

        Console.WriteLine();

        RunUndoBatch("=== Batch 2 ===", [
            new("There is a smell", Priority.Low),
            new("I don't like my neighbor", Priority.Low),
            new("Missing mail", Priority.Medium),
            new("I still don't like my neighbor", Priority.Low),
            new("There is garbage", Priority.Low),
            new("People are smoking", Priority.Low),
            new("People are drinking", Priority.Medium),
            new("It is noisy", Priority.Medium),
            new("There is graffiti on the wall", Priority.Medium),
        ], repeats: 4, handlesPerCycle: 3);
    }

    // Helper methods
    private static void PrintCounts()
    {
        PrintComplaintsCounts();
        PrintHistoryCounts();
        Console.WriteLine();
    }

    private static void PrintComplaintsCounts()
    {
        var queue = TestUtils.GetFieldValue<Queue<Complaint>>(
            null,
            typeof(ComplaintManager),
            QueueName);

        if (queue == null)
        {
            Console.WriteLine($"Field '{QueueName}' not found");
            return;

        }
        Console.WriteLine($"Complaints count: {queue.Count}");
    }
    
    private static void PrintHistoryCounts()
    {
        var stack = TestUtils.GetFieldValue<Stack<Complaint>>(
            null,
            typeof(ComplaintManager),
            StackName);

        if (stack == null)
        {
            Console.WriteLine($"Field '{StackName}' not found");
            return;
        }

        Console.WriteLine($"Complaint history count: {stack.Count}");
    }

    private static void ResetState()
    {
        var queue = TestUtils.GetFieldValue<Queue<Complaint>>(null, typeof(ComplaintManager), QueueName);
        var stack = TestUtils.GetFieldValue<Stack<Complaint>>(null, typeof(ComplaintManager), StackName);

        if (queue == null || stack == null)
        {
            Console.WriteLine($"Field '{QueueName}' and/or field '{StackName}' not found");
            return;
        }

        queue.Clear();
        stack.Clear();
    }

    private static void AddComplaints(List<Complaint> complaints)
    {
        complaints.ForEach(ComplaintManager.Add);
    }
}