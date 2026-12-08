namespace AdventOfCode2026.Day2a;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var program = File.ReadAllText(inputFile);
        var waypoints = "roygbv";
        var waypointsFilled = waypoints + waypoints;

        var pos = 0;
        foreach (var step in program)
        {
            var startPos = pos % waypoints.Length;
            var distance = waypointsFilled.IndexOf(step, startPos + 1) - startPos;
            pos += distance;
        }

        return pos;
    }
}
