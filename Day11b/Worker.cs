namespace AdventOfCode2026.Day11b;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        (long Start, long End)[] accs = [(2026L, 2026L)];
        var previousAccs = new List<(long Start, long End)>();
        foreach (var line in File.ReadAllLines(inputFile).Reverse())
        {
            var lineParts = line.Split(' ');
            previousAccs = [];
            foreach (var acc in accs)
            {
                (long Start, long End) previousAcc;
                if (lineParts[3] == "+")
                {
                    // acc = previousAcc + value
                    previousAcc = (acc.Start - long.Parse(lineParts[4]), acc.End - long.Parse(lineParts[4]));
                }
                else
                {
                    // acc = value - previousAcc
                    var v1 = long.Parse(lineParts[2]) - acc.Start;
                    var v2 = long.Parse(lineParts[2]) - acc.End;
                    previousAcc = (Math.Min(v1, v2), Math.Max(v1, v2));
                }

                if (lineParts.Length == 5)
                {
                    previousAccs.Add(previousAcc);
                }
                else
                {
                    var newAcc = FilterByCondition(previousAcc, lineParts, true);
                    if (newAcc.Start != -1)
                    {
                        previousAccs.Add(newAcc);
                    }
                    newAcc = FilterByCondition(acc, lineParts, false);
                    if (newAcc.Start != -1)
                    {
                        previousAccs.Add(newAcc);
                    }
                }
            }
            accs = MergeRanges(previousAccs).ToArray();
        }

        return previousAccs.Select(a => a.End - a.Start + 1).Sum();
    }

    List<(long Start, long End)> MergeRanges(List<(long Start, long End)> accs)
    {
        accs = accs.OrderBy(a => a.Start).ToList();
        bool hasMerged;
        do
        {
            hasMerged = false;
            for (var i = 0; i < accs.Count - 1 && !hasMerged; i++)
            {
                for (var j = i + 1; j < accs.Count && !hasMerged; j++)
                {
                    if (accs[j].Start <= accs[i].End + 1)
                    {
                        accs[i] = (accs[i].Start, Math.Max(accs[i].End, accs[j].End));
                        accs.RemoveAt(j);
                        hasMerged = true;
                    }
                }
            }
        }
        while (hasMerged);
        return accs;
    }

    (long Start, long End) FilterByCondition((long Start, long End) acc, string[] lineParts, bool isFulfilled)
    {
        var condition = long.Parse(lineParts[8]);
        if (lineParts[7] == "<")
        {
            if (condition < acc.Start) return isFulfilled ? (-1, -1) : acc;
            if (condition <= acc.End) return isFulfilled ? (acc.Start, condition - 1) : (condition, acc.End);
            return isFulfilled ? acc : (-1, -1);
        }
        else
        {
            if (condition > acc.End) return isFulfilled ? (-1, -1) : acc;
            if (condition >= acc.Start) return isFulfilled ? (condition + 1, acc.End) : (acc.Start, condition);
            return isFulfilled ? acc : (-1, -1);
        }

    }
}