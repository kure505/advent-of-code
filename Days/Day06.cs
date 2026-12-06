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
}