namespace AdventOfCode2026.Day6a;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var connections = new Dictionary<int, List<int>>();
        foreach (var line in File.ReadLines(inputFile))
        {
            var lineParts = line.Split("-,".ToCharArray()).Select(int.Parse);
            var from = lineParts.First();
            var to = lineParts.Skip(1).ToList();
            if (connections.ContainsKey(from))
            {
                connections[from].AddRange(to);
            }
            else
            {
                connections[from] = to;
            }
            foreach (var t in to)
            {
                if (connections.ContainsKey(t))
                {
                    connections[t].Add(from);
                }
                else
                {
                    connections[t] = [from];
                }
            }
        }

        var relevantLights = connections.Keys.ToList();
        while (relevantLights.Count > 1)
        {
            var lightsToIgnore = new List<int>();
            foreach (var light in relevantLights)
            {
                var connectionCount =
                    connections[light].Count(c => relevantLights.Contains(c));
                if (connectionCount < 4)
                {
                    lightsToIgnore.Add(light);
                }
            }
            relevantLights = [.. relevantLights.Except(lightsToIgnore)];
        }
        return relevantLights.First();
    }
}