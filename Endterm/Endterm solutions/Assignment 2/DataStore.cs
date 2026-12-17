class DataStore
{
    private int[][] Data { get; }
    public int Rows => Data.Length;

    public DataStore(int[][] data) => Data = data;

    public void Print()
    {
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Data[i].Length; j++)
            {
                Console.Write($"{Data[i][j]} ");
            }
            Console.WriteLine();
        }
    }

    public int GetAverage()
    {
        int sum = 0;
        int count = 0;
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Data[i].Length; j++)
            {
                sum += Data[i][j];
                count++;
            }
        }

        return sum / count;
    }

    public void Normalize()
    {
        int average = (int)GetAverage();
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Data[i].Length; j++)
            {
                Data[i][j] -= average;
            }
        }
    }

    public int GetMin() => GetMinOrMax(false);
    public int GetMax() => GetMinOrMax(true);

    private int GetMinOrMax(bool shouldFindMax)
    {
        int comparer = shouldFindMax ? 1 : -1;

        int min_or_max = Data[0][0];
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Data[i].Length; j++)
            {
                int elem = Data[i][j];
                min_or_max = elem.CompareTo(min_or_max) == comparer ? elem : min_or_max;
            }
        }

        return min_or_max;
    }
}