using System.Text;

namespace AOC2026.Days;

public class Day08
{
    private static string GetPassword(string seed, int start, int length)
    {
        StringBuilder generated = new(seed);

        int takeCount = 0;

        int index = 0;

        while (generated.Length < start + length)
        {
            for (int i = index + takeCount; i >= index; --i)
            {
                generated.Append(generated[i]);
            }
            ++takeCount;
            ++index;
        }

        return generated.ToString().Substring(start - 1, length);
    }

    public static string SolveProblem01(string inputStr)
    {
        string[] parameters = inputStr.Split('\n');
        string[] line1 = parameters[0].Split(' ');
        string[] line2 = parameters[1].Split(' ');
        string[] line3 = parameters[2].Split(' ');

        string seed = line1[1];
        int start = int.Parse(line2[2]);
        int length = int.Parse(line3[2]);

        return GetPassword(seed, start, length);
    }
}