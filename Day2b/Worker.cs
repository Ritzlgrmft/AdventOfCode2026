namespace AdventOfCode2026.Day2b;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var program = File.ReadAllText(inputFile);
        var waypoints = "roygbv";
        var waypointsFilled = waypoints + waypoints;
        var programGrouped = program
            .ToCharArray()
            .GroupBy(c => c);
        var instructionsToCheck = programGrouped
            .Select(g => g.Key)
            .ToList();

        var pos = 0;
        while (instructionsToCheck.Count > 0)
        {
            var nextInstruction = instructionsToCheck
                .Select(i => new { instruction = i, distance = CalculateDistance(pos, i) })
                .OrderByDescending(x => x.distance)
                .First();
            var nextInstructionCount = programGrouped.First(g => g.Key == nextInstruction.instruction).Count();
            pos += nextInstruction.distance + waypoints.Length * (nextInstructionCount - 1);
            instructionsToCheck.Remove(nextInstruction.instruction);
        }

        return pos;
    }

    private static int CalculateDistance(int pos, char instruction)
    {
        var waypoints = "roygbv";
        var waypointsFilled = waypoints + waypoints;
        var startPos = pos % waypoints.Length;
        var distance = waypointsFilled.IndexOf(instruction, startPos + 1) - startPos;
        return distance;
    }
}
