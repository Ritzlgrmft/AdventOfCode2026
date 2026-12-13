namespace AdventOfCode2026.Day10a;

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
        var count = 0L;
        for (var row = 0; row < region.Count; row++)
        {
            for (var col = 0; col < region[row].Length; col++)
            {
                if (region[row][col] == '@')
                {
                    count += GetShortestPath(region, row, col);
                }
            }
        }

        return count;
    }

    long GetShortestPath(List<string> region, int row, int col)
    {
        var visitedPositions = new List<(int Row, int Col)>();
        var positionsToCheck = new Queue<(int Row, int Col, int PathLength)>();
        positionsToCheck.Enqueue((row, col, 0));

        while (positionsToCheck.Count != 0)
        {
            var position = positionsToCheck.Dequeue();
            if (region[position.Row][position.Col] == 'S')
            {
                return position.PathLength;
            }
            visitedPositions.Add((position.Row, position.Col));
            if (region[position.Row - 1][position.Col] != '#' && !visitedPositions.Contains((position.Row - 1, position.Col)))
            {
                positionsToCheck.Enqueue((position.Row - 1, position.Col, position.PathLength + 1));
            }
            if (region[position.Row + 1][position.Col] != '#' && !visitedPositions.Contains((position.Row + 1, position.Col)))
            {
                positionsToCheck.Enqueue((position.Row + 1, position.Col, position.PathLength + 1));
            }
            if (region[position.Row][position.Col - 1] != '#' && !visitedPositions.Contains((position.Row, position.Col - 1)))
            {
                positionsToCheck.Enqueue((position.Row, position.Col - 1, position.PathLength + 1));
            }
            if (region[position.Row][position.Col + 1] != '#' && !visitedPositions.Contains((position.Row, position.Col + 1)))
            {
                positionsToCheck.Enqueue((position.Row, position.Col + 1, position.PathLength + 1));
            }
        }
        throw new ArgumentException("No shelter found");
    }
}