namespace AOC2026.Days;

public class Day06
{
    private static void CompleteGrid(string inputStr, List<int>[] grid, out int size)
    {
        size = 0;
        string[] lines = inputStr.Split('\n');

        foreach (string line in lines)
        {
            string[] vertexInfo = line.Split('-');
            string[] succs = vertexInfo[1].Split(',');

            int vertex = int.Parse(vertexInfo[0]);
            if (vertex > size) size = vertex;
            foreach (string succ in succs)
            {
                int succI = int.Parse(succ);

                (grid[vertex] ??= new List<int>()).Add(succI);
                (grid[succI] ??= new List<int>()).Add(vertex);
                if (succI > size) size = succI;
            }
        }

        ++size;
    }

    private static int InverseBfs(List<int>[] grid, Queue<int> queue)
    {
        int vertex = -1;
        while (queue.Count > 0)
        {
            vertex = queue.Dequeue();

            foreach (int succ in grid[vertex])
            {
                grid[succ].Remove(vertex);
                queue.Enqueue(succ);
            }
        }

        return vertex;
    }

    private static (int, int) EvalCords((int, int) cords1, (int, int)? cords2)
    {
        int x1 = cords1.Item1;
        int y1 = cords1.Item2;
        if (cords2 == null)
        {
            if (x1 > 0) return (x1 + 1, y1);
            else if (x1 < 0) return (x1 - 1, y1);
            else if (y1 > 0) return (x1, y1 + 1);
            else return (x1, y1 - 1);
        }
        else
        {
            int x2 = cords2.Value.Item1;
            int y2 = cords2.Value.Item2;

            if (x1 >= 0 && x2 >= 0)
            {
                if (y1 >= 0 && y2 >= 0)
                {
                    return (Math.Max(x1, x2), Math.Max(y1, y2));
                }
                else if (y1 <= 0 && y2 <= 0)
                {
                    return (Math.Max(x1, x2), Math.Min(y1, y2));
                }
            }
            else if (x1 <= 0 && x2 <= 0)
            {
                if (y1 >= 0 && y2 >= 0)
                {
                    return (Math.Min(x1, x2), Math.Max(y1, y2));
                }
                else if (y1 <= 0 && y2 <= 0)
                {
                    return (Math.Min(x1, x2), Math.Min(y1, y2));
                }
            }
        }
        return (0, 0); // This will not happen.
    }

    private static void SetCords(List<int>[] grid, Queue<int> queue, (int, int)[] coordinates)
    {
        while (queue.Count > 0)
        {
            int vertex = queue.Dequeue();

            foreach (int succ in grid[vertex])
            {
                if (coordinates[succ] == (0, 0))
                {
                    (int, int)? secondCords = null;
                    foreach (int succSucc in grid[succ])
                    {
                        if (succSucc != vertex && coordinates[succSucc] != (0, 0))
                        {
                            secondCords = coordinates[succSucc];
                            break;
                        }
                    }

                    coordinates[succ] = EvalCords(coordinates[vertex], secondCords);
                    queue.Enqueue(succ);
                }
            }
        }
    }

    private static bool TestCords((int, int)[] coordinates)
    {
        int x1 = coordinates[1].Item1;
        int y1 = coordinates[1].Item2;

        int x2 = coordinates[2].Item1;
        int y2 = coordinates[2].Item2;

        return x1 == x2 + 18 && y1 + 29 == y2;
    }

    private static (int, int)? TryCoordinates(List<int>[] grid, (int, int)[] baseCords, int start, int center)
    {
        if (start == 4)
        {
            (int, int)[] coordinates = new (int, int)[2500];
            Queue<int> queue = new();

            coordinates[center] = (67, 67);
            for (int i = 0; i < 4; ++i)
            {
                coordinates[grid[center][i]] = baseCords[i];
                queue.Enqueue(grid[center][i]);
            }

            SetCords(grid, queue, coordinates);
            if (TestCords(coordinates))
            {
                int x1 = 47;
                int y1 = 30;
                int x2 = coordinates[1].Item1;
                int y2 = coordinates[1].Item2;

                int x3 = coordinates[2026].Item1;
                int y3 = coordinates[2026].Item2;

                return (x3 + (x1 - x2), y3 + (y1 - y2));
            }
            else
            {
                return null;
            }
        }

        for (int i = start; i < 4; ++i)
        {
            (baseCords[start], baseCords[i]) = (baseCords[i], baseCords[start]);
            (int, int)? res = TryCoordinates(grid, baseCords, start + 1, center);
            if (res != null)
            {
                return res;
            }
            (baseCords[start], baseCords[i]) = (baseCords[i], baseCords[start]);
        }
        return null; // This will not happen.
    }

    public static int SolveProblem01(string inputStr)
    {
        List<int>[] grid = new List<int>[2500];

        CompleteGrid(inputStr, grid, out int size);

        Queue<int> queue = [];
        for (int i = 0; i < size; ++i)
        {
            if (grid[i] != null && grid[i].Count < 4)
            {
                queue.Enqueue(i);
            }
        }

        return InverseBfs(grid, queue);
    }

    public static (int, int) SolveProblem02(string inputStr)
    {
        int centerVert = SolveProblem01(inputStr);

        List<int>[] grid = new List<int>[2500];

        CompleteGrid(inputStr, grid, out int size);

        (int, int)[] baseCords = {(0, 1), (0, -1), (1, 0), (-1, 0)};

        (int, int) result = TryCoordinates(grid, baseCords, 0, centerVert).Value; // Literally cannot be null.
        return result;
    }
}