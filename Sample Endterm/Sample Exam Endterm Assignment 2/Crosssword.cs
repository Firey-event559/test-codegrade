public class Crossword{


    public char[,] Puzzle { get; set; }

        public Crossword(char[,] puzzle)
        {
            Puzzle = puzzle;
        }

    public void FillWord((int, char) placement, string word)
    {
        int number = placement.Item1;
        char direction = placement.Item2;

        int startRow = -1;
        int startCol = -1;
        string numStr = number.ToString();

        for (int r = 0; r < Puzzle.GetLength(0); r++)
        {
            for (int c = 0; c < Puzzle.GetLength(1); c++)
            {
                if (Puzzle[r, c].ToString() == numStr)
                {
                    startRow = r;
                    startCol = c;
                    break;
                }
            }
            if (startRow != -1)
            {
                break;
            }
        }

        bool validNum = startRow != -1;
        bool validDir = direction == 'h' || direction == 'v';

        if (!validNum)
        {
            Console.WriteLine("Invalid number");
        }

        if (!validDir)
        {
            Console.WriteLine("Invalid direction");
        }

        if (!validNum || !validDir)
        {
            return;
        }

        bool fits = false;
        if (direction == 'h')
        {
            fits = startCol + word.Length <= Puzzle.GetLength(1);
        }
        else if (direction == 'v')
        {
            fits = startRow + word.Length <= Puzzle.GetLength(0);
        }

        if (!fits)
        {
            Console.WriteLine("Word does not fit");
            return;
        }

        for (int i = 0; i < word.Length; i++)
        {
            if (direction == 'h')
            {
                Puzzle[startRow, startCol + i] = word[i];
            }
            else
            {
                Puzzle[startRow + i, startCol] = word[i];
            }
        }
    }

    public void PrintPuzzle(){
        for (int r = 0; r < Puzzle.GetLength(0); r++)
        {
            for (int c = 0; c < Puzzle.GetLength(1); c++)
            {
                Console.Write(Puzzle[r, c]);
            }
            Console.WriteLine();
        }
    }
    	
}