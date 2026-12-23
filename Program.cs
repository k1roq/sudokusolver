int[,] board = new int[9, 9];

bool isValid(int[,] board, int row, int col, int number)
{
    int boxRow = (row / 3) * 3;
    int boxCol = (col / 3) * 3;

    for (int i = 0; i < board.GetLength(0); i++)
    {
        if (board[row, i] == number)
        {
            return false;
        }
    }

    for (int j = 0; j < board.GetLength(1); j++)
    {
        if (board[j, col] == number)
        {
            return false;
        }
    }

    for (int i = 0; i < 3; i++)
    {
        for (int j = 0; j < 3; j++)
        {
            if (board[boxRow + i, boxCol + j] == number)
            {
                return false;
            }
        }
    }

    return true;
}

Random random = new Random();

bool SudokuSolver(int[,] board, Random random)
{
    int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
    for (int i = 0; i < numbers.Length; i++)
    {
        int j = random.Next(i, numbers.Length);
        int temp = numbers[i];
        numbers[i] = numbers[j];
        numbers[j] = temp;
    }

    for (int row = 0; row < board.GetLength(0); row++)
    {
        for (int col = 0; col < board.GetLength(1); col++)
        {
            if (board[row, col] == 0)
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (isValid(board, row, col, numbers[i]))
                    {
                        board[row, col] = numbers[i];

                        if (SudokuSolver(board, random))
                        {
                            return true;
                        }

                        board[row, col] = 0;
                    }
                }
                return false;
            }
        }
    }
    return true;
}

bool IsBoardValid(int[,] board)
{
    for (int row = 0; row < board.GetLength(0); row++)
    {
        for (int col = 0; col < board.GetLength(1); col++)
        {
            if (board[row, col] != 0)
            {
                int boxRow = (row / 3) * 3;
                int boxCol = (col / 3) * 3;

                for (int i = 0; i < board.GetLength(0); i++)
                {
                    if (i != col && board[row, i] == board[row, col])
                    {
                        return false;
                    }
                }

                for (int j = 0; j < board.GetLength(1); j++)
                {
                    if (j != row && board[j, col] == board[row, col])
                    {
                        return false;
                    }
                }

                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (((boxRow + i) != row || (boxCol + j) != col) &&
                            board[boxRow + i, boxCol + j] == board[row, col])
                        {
                            return false;
                        }
                    }
                }
            }
        }
    }

    return true;
}

int CountSolutions(int[,] board)
{
    int solutions = 0;
    bool foundEmpty = false;

    for (int i = 0; i < board.GetLength(0); i++)
    {
        for (int j = 0; j < board.GetLength(1); j++)
        {
            if (board[i, j] == 0)
            {
                foundEmpty = true;
            }
        }
    }

    if (!foundEmpty)
    {
        return solutions + 1;
    }

    for (int row = 0; row < board.GetLength(0); row++)
    {
        for (int col = 0; col < board.GetLength(1); col++)
        {
            if (board[row, col] == 0)
            {
                for (int i = 1; i < 10; i++)
                {
                    if (isValid(board, row, col, i))
                    {
                        board[row, col] = i;

                        solutions += CountSolutions(board);

                        board[row, col] = 0;

                        if (solutions >= 2)
                        {
                            return 2;
                        }
                    }
                }

                return solutions;
            }
        }
    }

    return solutions;
}

void SudokuGenerator(int[,] board)
{
    for (int row = 0; row < board.GetLength(0); row++)
    {
        for (int col = 0; col < board.GetLength(1); col++)
        {
            board[row, col] = 0;
        }
    }

    SudokuSolver(board, random);

    int emptycells = 0;
    int attempts = 0;
    while (emptycells < 30)
    {
        int deleterow = random.Next(0, 9);
        int deletecol = random.Next(0, 9);
        int originalnumber = board[deleterow, deletecol];
        attempts++;

        if (originalnumber == 0)
        {
            continue;
        }

        board[deleterow, deletecol] = 0;
        int solutions = CountSolutions(board);

        if (solutions != 1)
        {
            board[deleterow, deletecol] = originalnumber;
        }
        else
        {
            emptycells++;
        }

        if (attempts == 200)
        {
            break;
        }
    }
}

SudokuGenerator(board);

Console.WriteLine("Generated Sudoku:");
for (int row = 0; row < board.GetLength(0); row++)
{
    for (int col = 0; col < board.GetLength(1); col++)
    {
        Console.Write(board[row, col] == 0 ? "." : board[row, col].ToString());

        if ((col + 1) % 3 == 0 && col != 8)
        {
            Console.Write("|");
        }
        else
        {
            Console.Write(" ");
        }
    }

    Console.WriteLine();

    if ((row + 1) % 3 == 0 && row != 8)
    {
        Console.WriteLine("- - -+- - -+- - -");
    }
}

if (SudokuSolver(board, random))
{
    Console.WriteLine("\nSolved Sudoku:");

    for (int row = 0; row < board.GetLength(0); row++)
    {
        for (int col = 0; col < board.GetLength(1); col++)
        {
            Console.Write(board[row, col]);

            if ((col + 1) % 3 == 0 && col != 8)
            {
                Console.Write("|");
            }
            else
            {
                Console.Write(" ");
            }
        }

        Console.WriteLine();

        if ((row + 1) % 3 == 0 && row != 8)
        {
            Console.WriteLine("- - -+- - -+- - -");
        }
    }
}
else
{
    Console.WriteLine("There is no solution possible.");
}

Console.WriteLine();
Console.WriteLine($"Solutions: {CountSolutions(board)}");
