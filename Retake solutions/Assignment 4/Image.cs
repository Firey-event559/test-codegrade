public class Image
{
    private int rows;
    private int cols;
    public int[,] Grid;

    public Image(int[,] grid)
    {
        Grid = grid;
        rows = grid.GetLength(0);
        cols = grid.GetLength(1);
    }

    public void Paint(int row, int col, int targetColor, int newColor)
    {
        if (!IsInBounds(row, col))
            return;

        if (Grid[row, col] != targetColor)
            return;

        Grid[row, col] = newColor;

        // Recursive calls (4-directional)
        Paint(row + 1, col, targetColor, newColor); // down
        Paint(row - 1, col, targetColor, newColor); // up
        Paint(row, col + 1, targetColor, newColor); // right 
        Paint(row, col - 1, targetColor, newColor); // left
    }

    public int CountRegionSize(int row, int col, int color, bool[,] visited)
    {
        if (!IsInBounds(row, col))
            return 0;

        if (visited[row, col])
            return 0;

        if (Grid[row, col] != color)
            return 0;

        visited[row, col] = true;

        return 1
            + CountRegionSize(row + 1, col, color, visited)
            + CountRegionSize(row - 1, col, color, visited)
            + CountRegionSize(row, col + 1, color, visited)
            + CountRegionSize(row, col - 1, color, visited);
    }

    private bool IsInBounds(int x, int y)
    {
        return x >= 0 && x < rows && y >= 0 && y < cols;
    }
}