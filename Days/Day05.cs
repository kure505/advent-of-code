namespace AOC2026.Days;

public class Day05
{
    private static int AButton(int parameter, int val)
    {
        return val * 10 + parameter;
    }

    private static int TimesAButton(int parameter, int val)
    {
        return val * parameter;
    }

    private static int DivAButton(int parameter, int val)
    {
        return val / parameter;
    }

    private static int AtoBButton(int from, int to, int val)
    {
        if (from == 0 && val == 0)
        {
            return to;
        }

        int newVal = 0;
        int multiplier = 1;
        while (val != 0)
        {
            int digit = val % 10;
            if (digit == from)
            {
                newVal += multiplier * to;
            }
            else
            {
                newVal += multiplier * digit;
            }

            val /= 10;
            multiplier *= 10;
        }

        return newVal;
    }

    private static int OctButton(int val)
    {
        int newVal = 0;
        int multiplier = 1;

        while (val != 0)
        {
            int digit = val % 8;
            newVal += multiplier * digit;

            val /= 8;
            multiplier *= 10;
        }

        return newVal;
    }

    private static int BkspButton(int val)
    {
        return val / 10;
    }

    private static Func<int, int> PartialApp(Func<int, int , int> f, int parA) => x => f(parA, x);

    private static Func<int, int> PartialApp(Func<int, int, int, int> f, int parA, int parB) => x => f(parA, parB, x);

    private static Func<int, int>[] GetButtons(string inputStr)
    {
        string[] buttonsStr = inputStr.Split(' ');
        Func<int, int>[] buttons = new Func<int, int>[buttonsStr.Length];

        for (int i = 0; i < buttonsStr.Length; ++i)
        {
            string button = buttonsStr[i];
            if (button.Contains('*'))
            {
                int parA = int.Parse(button.Substring(2, button.Length - 3));
                buttons[i] = PartialApp(TimesAButton, parA);
            }
            else if (button.Contains('/'))
            {
                int parA = int.Parse(button.Substring(2, button.Length - 3));
                buttons[i] = PartialApp(DivAButton, parA);
            }
            else if (button.Contains('>'))
            {
                string[] pars = button.Split("->");
                int parA = int.Parse(pars[0].Trim('['));
                int parB = int.Parse(pars[1].Trim(']'));
                buttons[i] = PartialApp(AtoBButton, parA, parB);
            }
            else if (button == "[oct]")
            {
                buttons[i] = OctButton;
            }
            else if (button == "[bksp]")
            {
                buttons[i] = BkspButton;
            }
            else
            {
                int parA = int.Parse(button.Substring(1, button.Length - 2));
                buttons[i] = PartialApp(AButton, parA);
            }
        }

        return buttons;
    }

    private static void GetMost3(Func<int, int>[] buttons, HashSet<int> nums, int valNow, int counter)
    {
        if (counter == 3)
        {
            return;
        }

        foreach (Func<int, int> Button in buttons)
        {
            int newVal = Button(valNow);
            if (newVal == valNow) continue;

            nums.Add(newVal);
            GetMost3(buttons, nums, newVal, counter + 1);
        }
    }

    private static void GetMax4Digits(Func<int, int>[] buttons, HashSet<int> nums, int valNow)
    {
        foreach (Func<int, int> Button in buttons)
        {
            int newVal = Button(valNow);
            if (newVal >= 10000) continue;

            if (nums.Add(newVal))
            {
                GetMax4Digits(buttons, nums, newVal);
            }
        }
    }

    public static int SolveProblem01(string inputStr)
    {
        HashSet<int> nums = [0];

        GetMost3(GetButtons(inputStr), nums, 0, 0);

        int numSum = 0;
        foreach (int num in nums)
        {
            numSum += num;
        }
        return numSum;
    }

    public static int SolveProblem02(string inputStr)
    {
        HashSet<int> nums = [0];

        GetMax4Digits(GetButtons(inputStr), nums, 0);

        int numSum = 0;
        foreach (int num in nums)
        {
            numSum += num;
        }
        return numSum;
    }
}