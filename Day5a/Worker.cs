namespace AdventOfCode2026.Day5a;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var buttons = File.ReadAllText(inputFile).Split("[] ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
        var numbers = new List<int>();

        ProcessButtons(0, 3);

        return numbers
            .Distinct()
            .Sum();

        void ProcessButtons(int value, int depth)
        {
            numbers.Add(value);
            if (depth > 0)
            {
                foreach (var button in buttons)
                {
                    int newValue;
                    if (button.StartsWith('*'))
                    {
                        var multiplier = int.Parse(button[1..]);
                        newValue = value * multiplier;
                    }
                    else if (button.StartsWith('/'))
                    {
                        var divisor = int.Parse(button[1..]);
                        newValue = value / divisor;
                    }
                    else if (button.Contains("->"))
                    {
                        var range = button.Split("->");
                        newValue = int.Parse(value.ToString().Replace(range[0], range[1]));
                    }
                    else if (button == "oct")
                    {
                        newValue = int.Parse(Convert.ToString(value, 8));
                    }
                    else if (button == "bksp")
                    {
                        newValue = value / 10;
                    }
                    else
                    {
                        if (value == 0)
                        {
                            newValue = int.Parse(button);
                        }
                        else
                        {
                            newValue = int.Parse(value.ToString() + button);
                        }
                    }
                    ProcessButtons(newValue, depth - 1);
                }
            }
        }
    }
}