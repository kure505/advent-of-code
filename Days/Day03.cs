namespace AOC2026.Days;

public class Day03
{
    private static int CountSquares(string[] forest, int y, int x)
    {
        int squares = 0;

        for (int i = 1; (y + i < forest.Length) && (x + i < forest[0].Length); ++i)
        {
            if (forest[y+i][x+i] == '#' &&
                forest[y][x+i] == '#' &&
                forest[y+i][x] == '#')
            {
                ++squares;
            }
        }

        return squares;
    }


    /*
    --- Some vector math behind this solution ---

    A->B = (a, b)
    B->C = (b, -a)
    A->D = (b, -a)

    (The vector coordinates are in (Y, X) format for readability)
    */
    private static int CountAll(string[] forest, int y, int x)
    {
        int squares = 0;

        for (int i = y; i < forest.Length; ++i)
        {
            for (int j = x + 1; j < forest[0].Length; ++j)
            {
                if (forest[i][j] == '#')
                {
                    int vX = j - x;
                    int vY = i - y;

                    if (i + vX >= forest.Length || x - vY < 0)
                    {
                        continue;
                    }
                    else if (forest[i + vX][j - vY] == '#' &&
                             forest[y + vX][x - vY] == '#')
                    {
                        ++squares;
                    }
                }
            }
        }

        return squares;
    }

    private static int Solve(string inputStr, Func<string[], int, int, int> SquareCounter)
    {
        string[] forest = inputStr.Split('\n');
        int squareSum = 0;

        for (int i = 0; i < forest.Length - 1; ++i)
        {
            for (int j = 0; j < forest[0].Length - 1; ++j)
            {
                if (forest[i][j] == '#')
                {
                    squareSum += SquareCounter(forest, i, j);
                }
            }
        }

        return squareSum;
    }


    public static int SolveProblem01(string inputStr)
    {
        return Solve(inputStr, CountSquares);
    }

    public static int SolveProblem02(string inputStr)
    {
        return Solve(inputStr, CountAll);
    }
}