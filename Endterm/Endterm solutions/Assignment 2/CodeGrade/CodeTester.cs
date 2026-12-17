// Do not modify this file

static class CodeTester
{
    static void Main(string[] args)
    {
        switch (args[0])
        {
            case "Field": TestField(); return;
            case "Rows": TestRowCount(); return;
            case "Print": TestPrint(); return;
            case "Average": TestGetAverage(); return;
            case "Normalize": TestNormalize(); return;
            case "MinMax": TestMinMax(); return;
            default: throw new ArgumentOutOfRangeException($"{args[0]}", $"Unexpected args value: {args[0]}");
        }
    }

    public static void TestField()
    {
        Type classType = typeof(DataStore);
        TestUtils.PrintAreAccessModsPropertyCorrect(classType, "Data", "Private", null!);
        TestUtils.PrintPropertyType(classType, "Data");
    }

    public static void TestRowCount()
    {
        DataStore store = new([
            [1, 2],
            [3, 4, 5]]);
        Console.WriteLine(store.Rows); // 2

        store = new([
            [5, 6, 10]]);
        Console.WriteLine(store.Rows); // 1

        store = new([
            [7, 8, 2],
            [19, 10],
            [11],
            [40, 11, 56, 21]]);
        Console.WriteLine(store.Rows); // 4
    }

    public static void TestPrint()
    {
        Console.WriteLine("=== Batch 1 ===");
        DataStore store = new([
            [1, 2],
            [3, 4, 5]]);
        store.Print();

        Console.WriteLine("\n=== Batch 2 ===");
        store = new([
            [5, 6]]);
        store.Print();

        Console.WriteLine("\n=== Batch 3 ===");
        store = new([
            [7, 8, 2],
            [19, 10],
            [11],
            [40, 11, 56, 21]]);
        store.Print();
    }

    public static void TestGetAverage()
    {
        // Helper method
        static void PrintAverage(int average) => Console.WriteLine($"Average: {average}");
        
        DataStore store = new([
            [1, 2],
            [3, 4, 5]]);
        PrintAverage(store.GetAverage()); // 3

        store = new([
            [5, 6, 10]]);
        PrintAverage(store.GetAverage()); // 7

        store = new([
            [7, 8, 2],
            [19, 10],
            [11],
            [40, 11, 56, 21]]);
        PrintAverage(store.GetAverage()); // 18
    }

    public static void TestNormalize()
    {
        // Helper method
        static void NormalizeAndPrint(DataStore store)
        {
            store.Normalize();
            store.Print();
        }

        Console.WriteLine("=== Batch 1 ===");
        DataStore store = new([
            [1, 2],
            [3, 4, 5]]);
        NormalizeAndPrint(store);

        Console.WriteLine("\n=== Batch 2 ===");
        store = new([
            [5, 6, 10]]);
        NormalizeAndPrint(store);

        Console.WriteLine("\n=== Batch 3 ===");
        store = new([
            [-7, 8, -2],
            [-19, 11],
            [11],
            [40, 11, -56, 21]]);
        NormalizeAndPrint(store);
    }

    public static void TestMinMax()
    {
        // Helper method
        static void PrintMinMax(DataStore store)
        {
            Console.WriteLine($"Min: {store.GetMin()}");
            Console.WriteLine($"Max: {store.GetMax()}");
        }

        Console.WriteLine("=== Batch 1 ===");
        DataStore store = new([
            [1, 2],
            [3, 4, 5]]);
        PrintMinMax(store);

        Console.WriteLine("\n===Batch 2 ===");
        store = new([
            [5, 6, 10]]);
        PrintMinMax(store);

        Console.WriteLine("\n=== Batch 3 ===");
        store = new([
            [-7, 8, -2],
            [-19, 11],
            [11],
            [40, 11, -56, 21]]);
        PrintMinMax(store);
    }
}