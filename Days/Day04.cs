using System.Drawing;

namespace AOC2026.Days;

public class Day04
{
    private static bool CheckSame(string bcode, int len, int pos)
    {
        char color = '?';

        for (int i = 0; (i * len) + pos < bcode.Length; ++i)
        {
            if (bcode[(i * len) + pos] == '?')
            {
                continue;
            }

            if (color == '?')
            {
                color = bcode[(i * len) + pos];
            }
            else if (bcode[(i * len) + pos] != color)
            {
                return false;
            }
        }
        return true;
    }

    private static int PrintBCode(string bcode)
    {
        for (int len = 1; len <= bcode.Length; ++len)
        {
            bool works = true;

            for (int pos = 0; pos < len; ++pos)
            {
                if (!CheckSame(bcode, len, pos))
                {
                    works = false;
                    break;
                }
            }

            if (works) return len;
        }

        return 0;
    }

    public static int SolveProblem01(string inputStr)
    {
        string[] barcodes = inputStr.Split('\n');

        int required = 0;

        foreach (string barcode in barcodes)
        {
            required += PrintBCode(barcode);
        }

        return required;
    }

    public static int SolveProblem02(string inputStr)
    {
        string barcode = inputStr.Replace("\n", "");

        return PrintBCode(barcode);
    }
}