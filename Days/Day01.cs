namespace AOC2026.Days;

public class Day01
{
    private static (int, int) EliminateMaxMin(Dictionary<string, int> dict)
    {
        int maxCount = 0; // nothing is zero times, so it should be fine
        string mostCounted = "";

        int minCount = 0;
        string leastCounted = "";

        foreach (KeyValuePair<string, int> item in dict)
        {
            if (item.Value > maxCount)
            {
                maxCount = item.Value;
                mostCounted = item.Key;
            }

            if (item.Value < minCount || minCount == 0)
            {
                minCount = item.Value;
                leastCounted = item.Key;
            }
        }

        dict.Remove(mostCounted);

        if (mostCounted != leastCounted)
        {
            dict.Remove(leastCounted);
        }

        return (Convert.ToInt32(mostCounted), Convert.ToInt32(leastCounted));
    }

    public static (int, int) SolveProblem(string inputStr)
    {
        string[] lines = inputStr.Split("\n");

        Dictionary<string, int> countDict = new Dictionary<string, int>();

        foreach (string line in lines)
        {
            if (countDict.ContainsKey(line))
            {
                countDict[line] += 1;
            }
            else
            {
                countDict.Add(line, 1);
            }
        }

        var (first, last) = EliminateMaxMin(countDict);
        var (second, lastTwo) = EliminateMaxMin(countDict);
        var (third, lastThree) = EliminateMaxMin(countDict);

        return (first * second * third, last * lastTwo * lastThree);
    }
}