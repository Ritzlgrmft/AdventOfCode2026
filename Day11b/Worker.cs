namespace AdventOfCode2026.Day11b;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        List<(long Start, long End)> accs = [(2026L, 2026L)];
        foreach (var line in File.ReadAllLines(inputFile).Reverse())
        {
            var lineParts = line.Split(' ');
            var isAddition = lineParts[3] == "+";
            var value = long.Parse(isAddition ? lineParts[4] : lineParts[2]);
            var hasCondition = lineParts.Length > 5;
            var isLessThan = hasCondition && lineParts[7] == "<";
            var condition = hasCondition ? long.Parse(lineParts[8]) : 0L;

            var previousAccs = new List<(long Start, long End)>(accs.Count * 2);
            foreach (var acc in accs)
            {
                (long Start, long End) previousAcc;
                if (isAddition)
                {
                    // acc = previousAcc + value
                    previousAcc = (acc.Start - value, acc.End - value);
                }
                else
                {
                    // acc = value - previousAcc
                    previousAcc = (value - acc.End, value - acc.Start);
                }

                if (!hasCondition)
                {
                    previousAccs.Add(previousAcc);
                }
                else
                {
                    if (FilterByCondition(previousAcc, isLessThan, condition, true) is { } fulfilled)
                    {
                        previousAccs.Add(fulfilled);
                    }
                    if (FilterByCondition(acc, isLessThan, condition, false) is { } notFulfilled)
                    {
                        previousAccs.Add(notFulfilled);
                    }
                }
            }
            accs = MergeRanges(previousAccs);
        }

        return accs.Sum(a => a.End - a.Start + 1);
    }

    // Sort once, then merge overlapping or adjacent ranges in a single pass.
    static List<(long Start, long End)> MergeRanges(List<(long Start, long End)> accs)
    {
        accs.Sort((a, b) => a.Start.CompareTo(b.Start));
        var merged = new List<(long Start, long End)>(accs.Count);
        foreach (var acc in accs)
        {
            if (merged.Count > 0 && acc.Start <= merged[^1].End + 1)
            {
                merged[^1] = (merged[^1].Start, Math.Max(merged[^1].End, acc.End));
            }
            else
            {
                merged.Add(acc);
            }
        }
        return merged;
    }

    // Returns the part of the range for which the condition is (or is not) fulfilled, or null if that part is empty.
    static (long Start, long End)? FilterByCondition((long Start, long End) acc, bool isLessThan, long condition, bool isFulfilled)
    {
        if (isLessThan)
        {
            if (condition <= acc.Start) return isFulfilled ? null : acc;
            if (condition <= acc.End) return isFulfilled ? (acc.Start, condition - 1) : (condition, acc.End);
            return isFulfilled ? acc : null;
        }
        else
        {
            if (condition >= acc.End) return isFulfilled ? null : acc;
            if (condition >= acc.Start) return isFulfilled ? (condition + 1, acc.End) : (acc.Start, condition);
            return isFulfilled ? acc : null;
        }
    }
}
