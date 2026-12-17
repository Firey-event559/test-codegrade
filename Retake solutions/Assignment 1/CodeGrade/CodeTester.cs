// Do not modify this file

static class CodeTester
{
    private static readonly Type _processorType = typeof(Processor);

    private const string DecryptionQueueName = "_decryptionQueue";
    private const string AnalysisQueueName = "_analysisQueue";

    static void Main(string[] args)
    {
        switch (args[0])
        {
            case "Enums": TestEnums(); return;
            case "Queues": TestQueues(); return;
            case "Incoming": TestAddIncomingPacket(); return;
            case "Decrypt": TestDecryptNextAndMoveToAnalysis(); return;
            case "Analyze": TestAnalyzeNext(); return;
            case "Intensity": TestGetHighestIntensity(); return;
            default: throw new ArgumentOutOfRangeException($"{args[0]}", $"Unexpected args value: {args[0]}");
        }
    }

// Enum
    public static void TestEnums()
    {
        TestUtils.PrintAllEnumValues<Intensity>();
        Console.WriteLine();
        TestUtils.PrintAllEnumMembers<Status>();
    }

// Queue
    public static void TestQueues()
    {
        foreach (string queueName in new[] { DecryptionQueueName, AnalysisQueueName })
        {
            TestUtils.PrintFieldType<Processor>(queueName);
            TestUtils.PrintIsAccessModFieldCorrect<Processor>(queueName, "Private");
            TestUtils.PrintIsReadOnlyField<Processor>(queueName);
            Console.WriteLine();
        }
    }

// AddIncomingPacket
    public static void TestAddIncomingPacket()
    {
        Processor processor = new();
        Queue<SignalPacket>? decryptQueue = GetProcessorQueue(processor, DecryptionQueueName);
        
        // Helper method
        void PrintDecryptQueueCount() => Console.WriteLine($"Queue '{DecryptionQueueName}' count: {decryptQueue.Count}");

        PrintDecryptQueueCount();

        Console.WriteLine("\nAdding first package...");
        processor.AddIncomingPacket(new("TestData 1", Intensity.Moderate));
        PrintDecryptQueueCount();

        Console.WriteLine("\nAdding first package...");
        processor.AddIncomingPacket(new("TestData 2", Intensity.Extreme));
        PrintDecryptQueueCount();

        PrintPacketsInQueue(decryptQueue, DecryptionQueueName);
    }

// DecryptNextAndMoveToAnalysis
    public static void TestDecryptNextAndMoveToAnalysis()
    {
        Processor processor = new();

        Queue<SignalPacket> decryptionQueue = GetProcessorQueue(processor, DecryptionQueueName);
        Queue<SignalPacket> analysisQueue = GetProcessorQueue(processor, AnalysisQueueName);

        // Helper methods
        void DecryptNextAndMoveToAnalysis_Times(int times)
        {
            for (int i = 0; i < times; i++)
            {
                processor.DecryptNextAndMoveToAnalysis();
            }
        }
        void PrintPacketsInDecryptionQueue() => PrintPacketsInQueue(decryptionQueue, DecryptionQueueName);
        void PrintPacketsInAnalysisQueue() => PrintPacketsInQueue(analysisQueue, AnalysisQueueName);

        Console.WriteLine("====== Decrypt and move to analysis queue ======");
        
        Console.WriteLine("\n=== Test: No packets yet, but try to move anyway ===");
        DecryptNextAndMoveToAnalysis_Times(1);

        Console.WriteLine("\n=== Test: 3 packets to decryption ===");

        Console.WriteLine("Adding 3 packets...");
        processor.AddIncomingPacket(new("TestData 1", Intensity.Moderate));
        processor.AddIncomingPacket(new("TestData 2", Intensity.Extreme));
        processor.AddIncomingPacket(new("TestData 3", Intensity.Moderate));
        PrintPacketsInDecryptionQueue();
        PrintPacketsInAnalysisQueue();

        Console.WriteLine("\n3 packets in queue, but trying to move 4 to decryption...");
        DecryptNextAndMoveToAnalysis_Times(4);
        PrintPacketsInDecryptionQueue();
        PrintPacketsInAnalysisQueue();

        decryptionQueue.Clear();
        analysisQueue.Clear();

        Console.WriteLine("\n=== Test: 4 packets to decryption ===");
        processor.AddIncomingPacket(new("TestData 1", Intensity.Moderate));
        processor.AddIncomingPacket(new("TestData 2", Intensity.Extreme));
        DecryptNextAndMoveToAnalysis_Times(1);

        Console.WriteLine("\nCurrent queues:");
        PrintPacketsInDecryptionQueue();
        PrintPacketsInAnalysisQueue();
        Console.WriteLine();

        processor.AddIncomingPacket(new("TestData 3", Intensity.Moderate));
        DecryptNextAndMoveToAnalysis_Times(3);
        processor.AddIncomingPacket(new("TestData 4", Intensity.Weak));
        DecryptNextAndMoveToAnalysis_Times(1);

        Console.WriteLine("\nResulting queues:");
        PrintPacketsInDecryptionQueue();
        PrintPacketsInAnalysisQueue();
    }

// AnalyzeNext
    public static void TestDecryptAndMoveToAnalysis()
    {
        Processor processor = new();

        Queue<SignalPacket> decryptionQueue = GetProcessorQueue(processor, DecryptionQueueName);
        Queue<SignalPacket> analysisQueue = GetProcessorQueue(processor, AnalysisQueueName);

        // Helper methods
        void PrintPacketsInDecryptionQueue() => PrintPacketsInQueue(decryptionQueue, DecryptionQueueName);
        void PrintPacketsInAnalysisQueue() => PrintPacketsInQueue(analysisQueue, AnalysisQueueName);
        void MoveNextToAnalysis_Times(int times)
        {
            for (int i = 0; i < times; i++)
            {
                processor.AnalyzeNext();
            }
        }

        Console.WriteLine("====== Move to analysis queue ======");

        Console.WriteLine("\n=== Test: 3 packets to analysis ===");
        decryptionQueue.Enqueue(new("TestData 1", Intensity.Moderate));
        decryptionQueue.Enqueue(new("TestData 2", Intensity.Extreme));
        decryptionQueue.Enqueue(new("TestData 3", Intensity.Moderate));
        PrintPacketsInDecryptionQueue();
        PrintPacketsInAnalysisQueue();

        Console.WriteLine("\nMoving to analysis queue...");
        MoveNextToAnalysis_Times(3);

        PrintPacketsInDecryptionQueue();
        PrintPacketsInAnalysisQueue();

        decryptionQueue.Clear();
        analysisQueue.Clear();

        Console.WriteLine("\n=== 3 packets in queue, but trying to move 4 to analysis ===");
        decryptionQueue.Enqueue(new("TestData 1", Intensity.Moderate));
        decryptionQueue.Enqueue(new("TestData 2", Intensity.Extreme));
        decryptionQueue.Enqueue(new("TestData 3", Intensity.Moderate));
        PrintPacketsInDecryptionQueue();
        PrintPacketsInAnalysisQueue();

        Console.WriteLine("\nMoving to analysis queue...");
        MoveNextToAnalysis_Times(4);

        PrintPacketsInDecryptionQueue();
        PrintPacketsInAnalysisQueue();
    }

// ProcessAnalyzed
    public static void TestAnalyzeNext()
    {
        Processor processor = new();

        Queue<SignalPacket> analysisQueue = GetProcessorQueue(processor, AnalysisQueueName);

        Console.WriteLine("====== Process analyzed packets ======");

        Console.WriteLine("\n=== Empty analysis queue ===");
        AnalyzeNext_Times(processor, 1);

        Console.WriteLine("\n=== Analyze 3 packets ===");
        List<SignalPacket> packets = [
            new("TestData 1", Intensity.Moderate),
            new("TestData 2", Intensity.Extreme),
            new("TestData 3", Intensity.Moderate)
        ];
        packets.ForEach(processor.AddIncomingPacket);

        PrintPacketsInQueue(analysisQueue, AnalysisQueueName);

        Console.WriteLine("\nMoving all from decryption to analysis queue...");
        for (int i = 0; i < 3; i++)
        {
            processor.DecryptNextAndMoveToAnalysis();
        }
        PrintPacketsInQueue(analysisQueue, AnalysisQueueName);

        Console.WriteLine("\nAnalyzing all packets...");
        AnalyzeNext_Times(processor, packets.Count);

        Console.WriteLine("\n=== Analyze 4 packets ===");
        packets.Clear();

        packets = [
            new("TestData 1", Intensity.Moderate),
            new("TestData 2", Intensity.Extreme),
            new("TestData 3", Intensity.Moderate),
            new("TestData 4", Intensity.Weak)
        ];
        packets.ForEach(processor.AddIncomingPacket);

        for (int i = 0; i < packets.Count; i++)
        {
            processor.DecryptNextAndMoveToAnalysis();
        }
        PrintPacketsInQueue(analysisQueue, AnalysisQueueName);
        
        Console.WriteLine("\nAnalyzing all packets...");
        AnalyzeNext_Times(processor, packets.Count);
        PrintPacketsInQueue(analysisQueue, AnalysisQueueName);
    }

// GetHighestIntensity
    public static void TestGetHighestIntensity()
    {
        static void RunTest(
            string title,
            (string name, Intensity intensity)[] packets,
            int packetsToProcess)
        {
            Processor processor = new();
            Queue<SignalPacket> analysisQueue = GetProcessorQueue(processor, AnalysisQueueName);
            
            Console.WriteLine($"\n=== Test: {title} ===");

            foreach (var (name, intensity) in packets)
            {
                analysisQueue.Enqueue(new(name, intensity));
            }

            AnalyzeNext_Times(processor, packetsToProcess);

            Console.WriteLine($"Highest intensity: {processor.GetHighestIntensity()}");
        }

        Console.WriteLine("====== Process analyzed packets ======");

        Console.WriteLine("\n=== Test: Default intensity ===");
        Processor processor = new();
        Console.WriteLine($"Highest intensity: {processor.GetHighestIntensity()}");

        RunTest(
            "Extreme",
            [
                ("TestData 1", Intensity.Moderate),
                ("TestData 2", Intensity.Extreme),
                ("TestData 3", Intensity.Moderate),
            ],
            packetsToProcess: 3);

        RunTest(
            "Moderate",
            [
                ("TestData 1", Intensity.Moderate),
                ("TestData 2", Intensity.Weak),
                ("TestData 3", Intensity.Moderate),
                ("TestData 4", Intensity.Moderate),
            ],
            packetsToProcess: 4);

        RunTest(
            "Strong",
            [
                ("TestData 1", Intensity.Moderate),
                ("TestData 2", Intensity.Weak),
                ("TestData 3", Intensity.Strong),
                ("TestData 4", Intensity.Moderate),
            ],
            packetsToProcess: 4);

        RunTest(
            "Extreme not analyzed",
            [
                ("TestData 1", Intensity.Moderate),
                ("TestData 2", Intensity.Weak),
                ("TestData 3", Intensity.Strong),
                ("TestData 4", Intensity.Moderate),
                ("TestData 5", Intensity.Extreme),
            ],
            packetsToProcess: 4);
    }

// Helper methods

    private static void PrintPacketsInQueue(Queue<SignalPacket> queue, string name)
    {
        Console.WriteLine($"\nPackets in queue '{name}':");
        if (queue.Count == 0)
        {
            Console.WriteLine(" (None)");
            return;
        }

        foreach (var packet in queue)
        {
            Console.WriteLine($" - {packet}");
        }
    }

    private static Queue<SignalPacket> GetProcessorQueue(Processor processor, string fieldName)
    {
        Queue<SignalPacket>? queue = TestUtils.GetFieldValue<Queue<SignalPacket>>(processor, _processorType, fieldName);
        return queue ?? throw new InvalidOperationException($"Failed to retrieve field: {fieldName}");
    }

    private static void AnalyzeNext_Times(Processor processor, int times)
    {
        for (int i = 0; i < times; i++)
        {
            processor.AnalyzeNext();
        }
    }
}