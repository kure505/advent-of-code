namespace AOC2026.Days;

public class Day09
{
    private static class Parts
    {
        public const char
        Horizontal = '-',
        Vertical = '|',
        DLcorner = 'L',
        ULcorner = 'F',
        URcorner = '7',
        DRcorner = 'J';

        public static readonly HashSet<char> UpConnected = [Vertical, URcorner, ULcorner];
        public static readonly HashSet<char> LeftConnected = [Horizontal, DLcorner, ULcorner];
        public static readonly HashSet<char> RightConnected = [Horizontal, URcorner, DRcorner];
        public static readonly HashSet<char> DownConnected = [Vertical, DLcorner, DRcorner];
    }

    private static int GetPrice(char part, int y, int x)
    {
        int factor = 1 + y + (1000 * x);

        return part switch
        {
            Parts.Vertical => 2 * factor,
            Parts.Horizontal => 3 * factor,
            Parts.ULcorner => 5 * factor,
            Parts.URcorner => 7 * factor,
            Parts.DLcorner => 11 * factor,
            Parts.DRcorner => 13 * factor,
            _ => 0, // '#' or '.'
        };
    }

    private static bool TryFix(char[][] grid, int y, int x)
    {
        bool up = false;
        bool down = false;
        bool left = false;
        bool right = false;

        bool upBlock = false;
        bool downBlock = false;
        bool leftBlock = false;
        bool rightBlock = false;

        if (y - 1 >= 0 && Parts.UpConnected.Contains(grid[y - 1][x])) up = true;
        else if (y - 1 < 0 || grid[y - 1][x] != '.') upBlock = true;
        if (x - 1 >= 0 && Parts.LeftConnected.Contains(grid[y][x - 1])) left = true;
        else if (x - 1 < 0 || grid[y][x - 1] != '.') leftBlock = true;
        if (x + 1 < grid[0].Length && Parts.RightConnected.Contains(grid[y][x + 1])) right = true;
        else if (x + 1 >= grid[0].Length || grid[y][x + 1] != '.') rightBlock = true;
        if (y + 1 < grid.Length && Parts.DownConnected.Contains(grid[y + 1][x])) down = true;
        else if (y + 1 >= grid.Length || grid[y + 1][x] != '.') downBlock = true;

        char newPart;
        if (up && down) newPart = Parts.Vertical;
        else if (left && right) newPart = Parts.Horizontal;
        else if (up && left) newPart = Parts.DRcorner;
        else if (up && right) newPart = Parts.DLcorner;
        else if (down && left) newPart = Parts.URcorner;
        else if (down && right) newPart = Parts.ULcorner;

        else if (upBlock && leftBlock) newPart = Parts.ULcorner;
        else if (upBlock && downBlock) newPart = Parts.Horizontal;
        else if (upBlock && rightBlock) newPart = Parts.URcorner;
        else if (leftBlock && rightBlock) newPart = Parts.Vertical;
        else if (downBlock && leftBlock) newPart = Parts.DLcorner;
        else if (downBlock && rightBlock) newPart = Parts.DRcorner;

        else return false;

        grid[y][x] = newPart;
        return true;
    }

    private static long FixGrid(char[][] grid)
    {
        bool changed;
        long cost = 0;

        do
        {
            changed = false;
            for (int y = 0; y < grid.Length; ++y)
            {
                for (int x = 0; x < grid[0].Length; ++x)
                {
                    if (grid[y][x] == '.')
                        changed |= TryFix(grid, y, x);
                }
            }
        }   while (changed);

        for (int y = 0; y < grid.Length; ++y)
        {
            for (int x = 0; x < grid[0].Length; ++x)
            {
                cost += GetPrice(grid[y][x], y, x);
            }
        }

        return cost;
    }

    public static long SolveProblem01(string inputStr)
    {
        string[] lines = inputStr.Split('\n');
        char[][] grid = new char[lines.Length][];

        for (int i = 0; i < grid.Length; ++i)
        {
            grid[i] = lines[i].ToCharArray();
        }

        return FixGrid(grid);
    }
}