static class CodeTester
{
    static void Main(string[] args)
    {
        switch (args[0])
        {
            case "Paint": TestPaint(); return;
            case "CountRegionSize": TestCountRegionSize(); return;
            default:
                throw new ArgumentOutOfRangeException(
                $"{args[0]}", $"Unexpected args value: {args[0]}");
        }
    }

    public static void TestPaint()
    {
        TestUtils.PrintIsRecursive(
            typeof(Image),
            "Paint",
            new[] { typeof(int), typeof(int), typeof(int), typeof(int) });

        Console.WriteLine("\n=== Test 1: Simple fill ===");
        int[,] grid =
        {
            { 1, 1, 0 },
            { 1, 0, 0 },
            { 0, 0, 2 }
        };
        RunPaintTest(grid, 0, 0, 1, 2);

        Console.WriteLine("=== Test 2: Large connected region ===");
        int[,] largeRegion =
        {
            { 1, 1, 1, 2 },
            { 1, 1, 1, 2 },
            { 1, 1, 1, 2 },
            { 2, 2, 2, 2 }
        };
        RunPaintTest(largeRegion, 2, 2, 1, 5);

        Console.WriteLine("=== Test 3: Single pixel fill ===");
        int[,] singlePixel =
        {
            { 7, 3, 3 },
            { 3, 3, 3 },
            { 3, 3, 3 }
        };
        RunPaintTest(singlePixel, 0, 0, 7, 9);

        Console.WriteLine("=== Test 4: Fill entire grid (all same color) ===");
        int[,] uniformGrid =
        {
            { 4, 4, 4 },
            { 4, 4, 4 },
            { 4, 4, 4 }
        };

        RunPaintTest(uniformGrid, 1, 1, 4, 8);

        Console.WriteLine("=== Test 5: Target color does not match (no change expected) ===");
        int[,] noChange =
        {
            { 2, 2, 3 },
            { 2, 3, 3 },
            { 3, 3, 3 }
        };
        RunPaintTest(noChange, 0, 0, 7, 5);

        Console.WriteLine("=== Test 6: Out of bounds (no change expected) ===");
        int[,] outOfBounds =
        {
            { 1, 1, 1 },
            { 1, 1, 1 },
            { 1, 1, 1 }
        };

        RunPaintTest(outOfBounds, -1, 0, 1, 9);  // Invalid row

        Console.WriteLine("=== Test 7: Complex shape ===");
        int[,] complexShape =
        {
            { 1, 1, 1, 1, 1 },
            { 1, 2, 2, 2, 1 },
            { 1, 2, 1, 2, 1 },
            { 1, 2, 2, 2, 1 },
            { 1, 1, 1, 1, 1 }
        };

        RunPaintTest(complexShape, 0, 0, 1, 7);  // Fill the outer ring
        RunPaintTest(complexShape, 1, 2, 2, 8);  // Fill the inner ring
        RunPaintTest(complexShape, 2, 2, 1, 9);  // Fill the center isolated pixel

        Console.WriteLine("=== Test 8: Another complex shape ===");
        int[,] complexShape2 =
        {
            { 1, 1, 1, 1, 1, 1 },
            { 1, 2, 2, 2, 1, 1 },
            { 1, 2, 3, 2, 1, 1 },
            { 1, 2, 3, 2, 1, 1 },
            { 1, 1, 1, 2, 1, 1 }
        };
        RunPaintTest(complexShape2, 4, 4, 1, 7);  // outer
        RunPaintTest(complexShape2, 2, 1, 2, 8);  // middle
        RunPaintTest(complexShape2, 3, 2, 3, 9);  // inner
    }

    private static void RunPaintTest(int[,] grid, int row, int col, int targetColor, int newColor)
    {
        PrintPaintParameters(row, col, targetColor, newColor);
        PrintGrid(grid, "Before");
        var img = new Image(grid);

        img.Paint(row, col, targetColor, newColor);
        PrintGrid(grid, "After");
    }

    public static void TestCountRegionSize()
    {
        TestUtils.PrintIsRecursive(
            typeof(Image),
            nameof(Image.CountRegionSize),
            [typeof(int), typeof(int), typeof(int), typeof(bool[,])]);

        Console.WriteLine("\n=== Test 1 ===");
        int[,] grid =
        {
            { 2, 2, 2, 2, 2, 2 },
            { 2, 1, 1, 1, 2, 3 },
            { 2, 1, 1, 1, 2, 4 },
            { 2, 2, 2, 2, 2, 4 }
        };
        PrintGrid(grid, "Grid");

        RunCountRegionSizeTest(grid, 1, 1, 1);

        RunCountRegionSizeTest(grid, 0, 0, 2);
        RunCountRegionSizeTest(grid, 0, 1, 2);

        RunCountRegionSizeTest(grid, 1, 5, 3);

        RunCountRegionSizeTest(grid, 3, 5, 4);

        RunCountRegionSizeTest(grid, 5, 0, 2);
        RunCountRegionSizeTest(grid, 0, 0, 9);

        Console.WriteLine("\n=== Test 2 ===");

        grid = new int[3, 3]
        {
            { 1, 0, 1 },
            { 0, 1, 0 },
            { 1, 0, 1 }
        };
        PrintGrid(grid, "Grid");

        RunCountRegionSizeTest(grid, 0, 0, 1);
        RunCountRegionSizeTest(grid, 1, 1, 1);

        RunCountRegionSizeTest(grid, 1, 0, 0);
        RunCountRegionSizeTest(grid, 2, 1, 0);

        Console.WriteLine("\n=== Test 3 ===");
        grid = new int[4, 4]
        {
            { 1, 1, 1, 1 },
            { 1, 1, 0, 0 },
            { 1, 0, 0, 0 },
            { 1, 1, 1, 1 }
        };
        PrintGrid(grid, "Grid");

        RunCountRegionSizeTest(grid, 0, 0, 1);
        RunCountRegionSizeTest(grid, 0, 2, 1);
        RunCountRegionSizeTest(grid, 3, 3, 1);

        RunCountRegionSizeTest(grid, 2, 1, 0);
        RunCountRegionSizeTest(grid, 2, 2, 0);

        RunCountRegionSizeTest(grid, 2, 2, 5);

        Console.WriteLine("\n=== Test 4 ===");
        grid = new int[7, 7]
        {
            { 2, 2, 2, 2, 2, 2, 2 },
            { 2, 2, 2, 2, 2, 2, 2 },
            { 2, 2, 3, 3, 3, 2, 2 },
            { 2, 2, 3, 1, 3, 2, 2 },
            { 2, 2, 3, 3, 3, 2, 2 },
            { 2, 2, 2, 2, 2, 2, 2 },
            { 2, 2, 2, 2, 2, 2, 2 }
        };
        PrintGrid(grid, "Grid");

        RunCountRegionSizeTest(grid, 1, 1, 2);
        RunCountRegionSizeTest(grid, 2, 2, 3);
        RunCountRegionSizeTest(grid, 3, 3, 1);

        Console.WriteLine("\n=== Test 5 ===");
        grid = new int[6, 7]
        {
            { 3, 3, 3, 3, 3, 3, 3 },
            { 3, 2, 2, 2, 2, 2, 3 },
            { 3, 2, 1, 1, 1, 1, 1 },
            { 3, 2, 1, 1, 1, 2, 3 },
            { 3, 2, 1, 1, 1, 2, 3 },
            { 3, 3, 3, 3, 3, 3, 3 }
        };
        PrintGrid(grid, "Grid");

        RunCountRegionSizeTest(grid, 0, 6, 3);
        RunCountRegionSizeTest(grid, 4, 5, 2);
        RunCountRegionSizeTest(grid, 2, 1, 2);
        RunCountRegionSizeTest(grid, 2, 2, 1);

        Console.WriteLine("\n=== Test 6 ===");
        grid = new int[4, 9]
        {
            { 2, 2, 2, 2, 2, 2, 2, 2, 2 },
            { 2, 1, 1, 2, 3, 3, 2, 4, 2 },
            { 2, 1, 1, 2, 3, 3, 2, 4, 2 },
            { 2, 2, 2, 2, 2, 2, 2, 2, 2 }
        };
        PrintGrid(grid, "Grid");

        RunCountRegionSizeTest(grid, 1, 1, 1);
        RunCountRegionSizeTest(grid, 1, 3, 2);
        RunCountRegionSizeTest(grid, 1, 4, 3);
        RunCountRegionSizeTest(grid, 1, 7, 4);
    }

    private static void PrintPaintParameters(int row, int col, int targetColor, int newColor)
    {
        Console.WriteLine($"Painting row {row}, column {col}, changing {targetColor} to {newColor}");
    }

    private static void PrintGrid(int[,] grid, string label)
    {
        Console.WriteLine($"{label}:");
        for (int r = 0; r < grid.GetLength(0); r++)
        {
            for (int c = 0; c < grid.GetLength(1); c++)
            {
                Console.Write(grid[r, c] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    private static void RunCountRegionSizeTest(int[,] grid, int row, int col, int color)
    {
        var img = new Image(grid);
        bool[,] visited = new bool[grid.GetLength(0), grid.GetLength(1)];

        int result = img.CountRegionSize(row, col, color, visited);
        if (result == 0)
        {
            Console.WriteLine($"No region at ({row},{col}) with color {color}");
        }
        else
        {
            Console.WriteLine($"Pixel ({row},{col}) with color {color} is in a region with {result} pixels");
        }
    }
}