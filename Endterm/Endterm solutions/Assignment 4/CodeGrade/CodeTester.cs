static class CodeTester
{
    static void Main(string[] args)
    {
        switch (args[0])
        {
            case "Search": TestSearchReferences(); return;
            case "Count": TestDeepCountReferences(); return;
            default: throw new ArgumentOutOfRangeException($"{args[0]}", $"Unexpected args value: {args[0]}");
        }
    }

    public static void TestSearchReferences()
    {
        TestUtils.PrintIsRecursive(typeof(ResearchPaperUtils), "Search", [typeof(ResearchPaper), typeof(string)]);

        Console.WriteLine("\n=== Test 1: empty references ===");
        Console.WriteLine(@"
        A
        (no references)
        ".Replace("        ", ""));
        ResearchPaper a = new("A");
        PrintSearch(a, "A");
        PrintSearch(a, "B");

        Console.Write($"\n=== Test 2: Simple graph ===");
        Console.WriteLine(@"
        A
        ├─ B
        └─ C
        ".Replace("        ", ""));
        ResearchPaper b = new("B");
        ResearchPaper c = new("C");
        a.References = [b, c];

        PrintSearch(a, "B");
        PrintSearch(a, "C");
        PrintSearch(a, "X");
        PrintSearch(b, "A");
        PrintSearch(b, "B");

        Console.Write("\n=== Test 3: Deeper graph ===");
        Console.WriteLine(@"
        A
        ├─ B
        │  └─ D
        └─ C
        ".Replace("        ", ""));
        ResearchPaper d = new("D");
        b.References = [d];

        PrintSearch(a, "D");
        PrintSearch(b, "B");
        PrintSearch(b, "D");
        PrintSearch(b, "A");
        PrintSearch(c, "D");
        PrintSearch(a, "X");

        Console.Write("\n=== Test 4: Even deeper graph ===");
        Console.WriteLine(@"
        A
        ├─ B
        │  └─ D
        │     ├─ E
        │     ├─ F
        │     │  └─ H
        │     └─ G
        └─ C
        ".Replace("        ", ""));
        ResearchPaper e = new("E");
        ResearchPaper f = new("F");
        ResearchPaper g = new("G");
        ResearchPaper h = new("H");

        d.References = [e, f, g];
        f.References = [h];

        PrintSearch(a, "E");
        PrintSearch(a, "H");
        PrintSearch(b, "H");
        PrintSearch(c, "E");
        PrintSearch(d, "G");
        PrintSearch(d, "X");
        PrintSearch(a, "X");
    }

    public static void TestDeepCountReferences()
    {
        TestUtils.PrintIsRecursive(typeof(ResearchPaperUtils), "DeepCountReferences", [typeof(ResearchPaper)]);

        Console.WriteLine("\n=== Test 1: empty references ===");
        Console.WriteLine(@"
        A
        (no references)
        ".Replace("        ", ""));
        ResearchPaper a = new("A");
        PrintCount(a);

        Console.WriteLine("\n=== Test 2: Simple graph ===");
        Console.WriteLine(@"
        A
        ├─ B
        └─ C
        ".Replace("        ", ""));

        ResearchPaper b = new("B");
        ResearchPaper c = new("C");
        a.References = [b, c];
        PrintCount(a);
        PrintCount(b);

        Console.Write("\n=== Test 3: Deeper graph ===");
        Console.WriteLine(@"
        A
        ├─ B
        │  └─ D
        └─ C
        ".Replace("        ", ""));
        ResearchPaper d = new("D");
        b.References = [d];
        PrintCount(a);
        PrintCount(b);

        Console.Write("\n=== Test 4: Even deeper graph ===");
        Console.WriteLine(@"
        A
        ├─ B
        │  └─ D
        │     ├─ E
        │     ├─ F
        │     │  └─ H
        │     └─ G
        └─ C
        ".Replace("        ", ""));
        ResearchPaper e = new("E");
        ResearchPaper f = new("F");
        ResearchPaper g = new("G");
        ResearchPaper h = new("H");

        d.References = [e, f, g];
        f.References = [h];
        PrintCount(a);
        PrintCount(b);
        PrintCount(d);
    }

    private static void PrintSearch(ResearchPaper paper, string name)
    {
        string result = ResearchPaperUtils.Search(paper, name)
            ? $"Found {name}"
            : $"Missing {name}";
        Console.WriteLine($"{result} in {paper?.Name}");
    }

    private static void PrintCount(ResearchPaper paper)
    {
        int count = ResearchPaperUtils.DeepCountReferences(paper);
        Console.WriteLine($"Paper {paper.Name} has {count} reference papers in its reference graph");
    }
}