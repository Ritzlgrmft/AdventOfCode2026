namespace AdventOfCode2026.Day10b;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var costs = 1L;
        var region = new List<string>();
        foreach (var line in File.ReadLines(inputFile))
        {
            if (!string.IsNullOrEmpty(line))
            {
                region.Add(line);
            }
            else
            {
                costs *= CountInstructions(region);
                region = [];
            }
        }
        costs *= CountInstructions(region);

        return costs;
    }

    long CountInstructions(List<string> region)
    {
        var robots = new List<(int Row, int Col)>();
        for (var row = 0; row < region.Count; row++)
        {
            for (var col = 0; col < region[row].Length; col++)
            {
                if (region[row][col] == '@')
                {
                    robots.Add((row, col));
                }
            }
        }

        return GetShortestPath(region, robots);
    }

    static readonly (int Row, int Col)[] Directions = [(-1, 0), (1, 0), (0, -1), (0, 1)];

    long GetShortestPath(List<string> region, List<(int Row, int Col)> robots)
    {
        var distanceToShelter = GetDistancesToShelter(region);

        // A*: priority is (estimated total length, -path length) so that among equal
        // estimates the state that has already progressed further is expanded first.
        var positionsToCheck = new PriorityQueue<(List<(int Row, int Col)> Robots, int PathLength), (int, int)>();
        var bestPathLengths = new Dictionary<string, int> { [GetKey(robots)] = 0 };
        positionsToCheck.Enqueue((robots, 0), (Heuristic(robots, distanceToShelter), 0));

        while (positionsToCheck.Count != 0)
        {
            var position = positionsToCheck.Dequeue();
            if (bestPathLengths[GetKey(position.Robots)] < position.PathLength)
            {
                // A shorter path to this state was found after this one was queued.
                continue;
            }
            if (position.Robots.All(r => region[r.Row][r.Col] == 'S'))
            {
                return position.PathLength;
            }
            EnqueuePosition(region, position, r => (r.Row - 1, r.Col), positionsToCheck, bestPathLengths, distanceToShelter);
            EnqueuePosition(region, position, r => (r.Row + 1, r.Col), positionsToCheck, bestPathLengths, distanceToShelter);
            EnqueuePosition(region, position, r => (r.Row, r.Col - 1), positionsToCheck, bestPathLengths, distanceToShelter);
            EnqueuePosition(region, position, r => (r.Row, r.Col + 1), positionsToCheck, bestPathLengths, distanceToShelter);
        }
        throw new ArgumentException("No shelter found");
    }

    void EnqueuePosition(
        List<string> region,
        (List<(int Row, int Col)> Robots, int PathLength) position,
        Func<(int Row, int Col), (int Row, int Col)> move,
        PriorityQueue<(List<(int Row, int Col)> Robots, int PathLength), (int, int)> positionsToCheck,
        Dictionary<string, int> bestPathLengths,
        int[,] distanceToShelter)
    {
        var newRobots = new List<(int Row, int Col)>();
        var moved = false;
        foreach (var robot in position.Robots)
        {
            var target = move(robot);
            // A robot blocked by a wall stays where it is.
            if (region[target.Row][target.Col] == '#')
            {
                newRobots.Add(robot);
            }
            else
            {
                newRobots.Add(target);
                moved = true;
            }
        }
        if (!moved)
        {
            return;
        }

        var heuristic = Heuristic(newRobots, distanceToShelter);
        if (heuristic == int.MaxValue)
        {
            // Some robot can no longer reach any shelter.
            return;
        }

        var pathLength = position.PathLength + 1;
        var key = GetKey(newRobots);
        if (bestPathLengths.TryGetValue(key, out var best) && best <= pathLength)
        {
            return;
        }
        bestPathLengths[key] = pathLength;
        positionsToCheck.Enqueue((newRobots, pathLength), (pathLength + heuristic, -pathLength));
    }

    // Lower bound for the remaining steps: every robot moves at most one cell per step,
    // so all robots need at least as many steps as the robot farthest from a shelter.
    static int Heuristic(List<(int Row, int Col)> robots, int[,] distanceToShelter) =>
        robots.Max(r => distanceToShelter[r.Row, r.Col]);

    // Breadth-first search from all shelters at once: shortest distance from every cell to its nearest 'S'.
    static int[,] GetDistancesToShelter(List<string> region)
    {
        var rows = region.Count;
        var cols = region.Max(l => l.Length);
        var distances = new int[rows, cols];
        var queue = new Queue<(int Row, int Col)>();
        for (var row = 0; row < rows; row++)
        {
            for (var col = 0; col < cols; col++)
            {
                if (col < region[row].Length && region[row][col] == 'S')
                {
                    distances[row, col] = 0;
                    queue.Enqueue((row, col));
                }
                else
                {
                    distances[row, col] = int.MaxValue;
                }
            }
        }

        while (queue.Count != 0)
        {
            var (row, col) = queue.Dequeue();
            foreach (var (dRow, dCol) in Directions)
            {
                var nextRow = row + dRow;
                var nextCol = col + dCol;
                if (nextRow < 0 || nextRow >= rows || nextCol < 0 || nextCol >= region[nextRow].Length
                    || region[nextRow][nextCol] == '#' || distances[nextRow, nextCol] != int.MaxValue)
                {
                    continue;
                }
                distances[nextRow, nextCol] = distances[row, col] + 1;
                queue.Enqueue((nextRow, nextCol));
            }
        }
        return distances;
    }

    static string GetKey(List<(int Row, int Col)> robots) =>
        string.Join(';', robots.Select(r => $"{r.Row},{r.Col}"));
}
