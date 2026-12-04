namespace AOC2026.Days;

public class Day02
{
    enum Color
    {
        Red,
        Orange,
        Yellow,
        Green,
        Blue,
        Violet
    }

    internal class ColorSorter : IComparer<char>
    {
        public int Compare(char clrChar1, char clrChar2)
        {
            Color clr1 = GetColor(clrChar1);
            Color clr2 = GetColor(clrChar2);

            if (clr1 == clr2) return 0;

            if (clr1 == Color.Red)
            {
                return -1;
            }
            else if (clr2 == Color.Red)
            {
                return 1;
            }
            else
            {
                return ((int)clr2).CompareTo((int)clr1);
            }
        }
    }

    private static Color GetColor(char colorChar)
    {
        switch (colorChar)
        {
            case 'r':
                return Color.Red;
            case 'o':
                return Color.Orange;
            case 'g':
                return Color.Green;
            case 'b':
                return Color.Blue;
            case 'y':
                return Color.Yellow;
            default:
                return Color.Violet;
        }
    }

    private static int CalculateDist(Color clrNow, Color clrNext)
    {
        if (clrNow < clrNext)
        {
            return (int)clrNext - (int)clrNow;
        }
        else
        {
            return 6 - (int)clrNow + (int)clrNext;
        }
    }

    public static int Solve(char[] inputStr)
    {
        Color clrNow = Color.Red;
        int distance = 0;

        foreach (char colorChar in inputStr)
        {
            Color clrNext = GetColor(colorChar);

            distance += CalculateDist(clrNow, clrNext);
            clrNow = clrNext;
        }

        return distance;
    }

    public static int SolveProblem01(string inputStr)
    {
        char[] charArr = inputStr.ToCharArray();
        return Solve(charArr);
    }

    public static int SolveProblem02(string inputStr)
    {
        char[] charArr = inputStr.ToCharArray();
        Array.Sort(charArr, new ColorSorter());

        return Solve(charArr);
    }

    /*
    ----- BONUS -----

    Admittedly bad solution for the second problem using backtracking.
    It should still be somehow correct yet innefective.

    private static int SolveRec(int index, char[] colorStr, Color clrNow, int distance)
    {
        if (index == colorStr.Length)
        {
            return distance;
        }

        int maxDist = 0;
        bool[] colorCheck = {false, false, false, false, false, false};
        int checkSum = 0;

        for (int i = index; i < colorStr.Length; ++i)
        {
            if (checkSum == 6) break;
            Color clrNext = GetColor(colorStr[i]);
            if (!colorCheck[(int) clrNext])
            {
                colorCheck[(int) clrNext] = true;
                checkSum += 1;
            }
            else
            {
                continue;
            }

            char tmp = colorStr[index];
            colorStr[index] = colorStr[i];
            colorStr[i] = tmp;

            int distNow = SolveRec(index + 1, colorStr, clrNext, distance + CalculateDist(clrNow, clrNext));
            colorStr[i] = colorStr[index];
            colorStr[index] = tmp;

            if (distNow > maxDist)
            {
                maxDist = distNow;
            }
        }
        return maxDist;
    }
    */
}
