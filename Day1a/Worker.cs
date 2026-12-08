namespace AdventOfCode2026.Day1a;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var ids = new List<int>();
        foreach (var line in File.ReadLines(inputFile))
        {
            ids.Add(int.Parse(line));
        }

        var idGroups = ids
            .GroupBy(id => id)
            .OrderByDescending(group => group.Count())
            .Take(3);

        return idGroups
            .Aggregate(1L, (acc, group) => acc * group.Key);
    }
}
