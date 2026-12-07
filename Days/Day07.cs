using System.Reflection.Metadata.Ecma335;

namespace AOC2026.Days;

public class Day07
{
    private static (int, int) EvalInstr(string[] instr, string[] instructions)
    {
        if (instr[2] == "at")
        {
            string[] cordsString = instr[3].Split(',');
            return (int.Parse(cordsString[0]), int.Parse(cordsString[1]));
        }
        else if (instr[2] == "between")
        {
            (int, int) cordVar1 = EvalVarRec(instr[3], instructions);
            (int, int) cordVar2 = EvalVarRec(instr[5], instructions);

            int x1 = cordVar1.Item1;
            int y1 = cordVar1.Item2;
            int x2 = cordVar2.Item1;
            int y2 = cordVar2.Item2;

            return ((x1 + x2) / 2, (y1 + y2) / 2);
        }
        else
        {
            string[] cordsString = instr[2].Split(',');
            (int, int) cordVar1 = (int.Parse(cordsString[0]), int.Parse(cordsString[1]));
            (int, int) cordVar2 = EvalVarRec(instr[4], instructions);

            int x1 = cordVar1.Item1;
            int y1 = cordVar1.Item2;
            int x2 = cordVar2.Item1;
            int y2 = cordVar2.Item2;

            return (x1 + x2, y1 + y2);
        }
    }

    private static (int, int) EvalVarRec(string var, string[] instructions)
    {
        foreach (string line in instructions)
        {
            string[] words = line.Split(' ');
            if (words[0] == var)
            {
                return EvalInstr(words, instructions);
            }
        }

        return (67, 67); // This will never happen if the puzzle is solvable.
    }

    public static (int, int) SolveProblem01(string inputStr)
    {
        string[] instructions = inputStr.Split('\n');

        return EvalVarRec("SHOVEL", instructions);
    }

    public static (int, int) SolveProblem02(string inputStr)
    {
        string[] instructions = inputStr.Split('\n');
        Dictionary<string, (int, int)> varValues = [];

        while (!varValues.ContainsKey("X"))
        {
            // do something
        }
    }

    // (x1 + x2) / 2 = x3
    // x1 + x2 = 2 * x3
    // x1 = 2 * x3 - x2
    // x2 = 2 * x3 - x1
}