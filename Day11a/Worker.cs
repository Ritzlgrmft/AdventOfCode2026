namespace AdventOfCode2026.Day11a;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var acc = 2026L;
        foreach (var line in File.ReadAllLines(inputFile))
        {
            var lineParts = line.Split(' ');

            var isConditionFulfilled = true;
            if (lineParts.Length > 5)
            {
                var condition = long.Parse(lineParts[8]);
                if (lineParts[7] == "<" && acc >= condition)
                {
                    isConditionFulfilled = false;
                }
                else if (lineParts[7] == ">" && acc <= condition)
                {
                    isConditionFulfilled = false;
                }
            }

            if (isConditionFulfilled)
            {
                if (lineParts[3] == "+")
                {
                    acc = acc + long.Parse(lineParts[4]);
                }
                else
                {
                    acc = long.Parse(lineParts[2]) - acc;
                }
            }
        }

        return acc;
    }


}