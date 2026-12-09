namespace AdventOfCode2026.Day6b;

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

        var lightsToPlace = connections.Keys.ToList();
        int[,] lightGrid = null;
        var startRow = 0;
        var startCol = 0;
        while (lightsToPlace.Count > 1)
        {
            var lights2 = new List<int>();
            var lights3 = new List<int>();
            var lights4 = new List<int>();
            foreach (var light in lightsToPlace)
            {
                var connectionCount =
                    connections[light].Count(c => lightsToPlace.Contains(c));
                switch (connectionCount)
                {
                    case 2:
                        lights2.Add(light);
                        break;
                    case 3:
                        lights3.Add(light);
                        break;
                    case 4:
                        lights4.Add(light);
                        break;
                    default:
                        throw new InvalidOperationException($"Unexpected connection count: {connectionCount}");
                }
            }

            var lights2To3Connections = new Dictionary<int, List<int>>();
            foreach (var light in lights2)
            {
                lights2To3Connections[light] = [.. connections[light].Where(c => lights3.Contains(c))];
            }

            var lights3To3Connections = new Dictionary<int, List<int>>();
            foreach (var light in lights3)
            {
                lights3To3Connections[light] = [.. connections[light].Where(c => lights3.Contains(c))];
            }

            var lights3To2Connections = new Dictionary<int, List<int>>();
            foreach (var light in lights3)
            {
                lights3To2Connections[light] = [.. connections[light].Where(c => lights2.Contains(c))];
            }

            lightGrid ??= new int[lights3.Count / 4 + 2, lights3.Count / 4 + 2];
            var size = lightGrid.GetLength(0) - 1 - 2 * startRow;

            // top left corner
            var currentCell = lights2To3Connections.First().Key;
            lightGrid[startRow, startCol] = currentCell;
            var nextCell = lights2To3Connections[currentCell].First();

            // top row 
            for (var col = 1; col < size; col++)
            {
                lightGrid[startRow, startCol + col] = nextCell;
                if (lights3To3Connections[nextCell].Any(c => c != currentCell))
                {
                    nextCell = lights3To3Connections[nextCell].First(c => c != currentCell);
                }
                else
                {
                    nextCell = lights3To2Connections[nextCell].First(c => c != currentCell);
                }
                currentCell = lightGrid[startRow, startCol + col];
            }

            // top right corner
            lightGrid[startRow, startCol + size] = nextCell;
            nextCell = lights2To3Connections[nextCell].First(c => c != currentCell);
            currentCell = nextCell;

            // right column
            for (var row = 1; row < size; row++)
            {
                lightGrid[startRow + row, startCol + size] = nextCell;
                if (lights3To3Connections[nextCell].Any(c => c != currentCell))
                {
                    nextCell = lights3To3Connections[nextCell].First(c => c != currentCell);
                }
                else
                {
                    nextCell = lights3To2Connections[nextCell].First(c => c != currentCell);
                }
                currentCell = lightGrid[startRow + row, startCol + size];
            }

            // bottom right corner
            lightGrid[startRow + size, startCol + size] = nextCell;
            nextCell = lights2To3Connections[nextCell].First(c => c != currentCell);
            currentCell = nextCell;

            // bottom row 
            for (var col = size - 1; col >= 1; col--)
            {
                lightGrid[startRow + size, startCol + col] = nextCell;
                if (lights3To3Connections[nextCell].Any(c => c != currentCell))
                {
                    nextCell = lights3To3Connections[nextCell].First(c => c != currentCell);
                }
                else
                {
                    nextCell = lights3To2Connections[nextCell].First(c => c != currentCell);
                }
                currentCell = lightGrid[startRow + size, startCol + col];
            }

            // bottom left corner
            lightGrid[startRow + size, startCol] = nextCell;
            nextCell = lights2To3Connections[nextCell].First(c => c != currentCell);
            currentCell = nextCell;

            // left column
            for (var row = size - 1; row >= 1; row--)
            {
                lightGrid[startRow + row, startCol] = nextCell;
                if (lights3To3Connections[nextCell].Any(c => c != currentCell))
                {
                    nextCell = lights3To3Connections[nextCell].First(c => c != currentCell);
                }
                else
                {
                    nextCell = lights3To2Connections[nextCell].First(c => c != currentCell);
                }
                currentCell = lightGrid[startRow + row, startCol];
            }

            lightsToPlace = lights4;
            startRow++;
            startCol++;
        }
        lightGrid[startRow, startCol] = lightsToPlace.First();

        for (var row = 0; row < lightGrid.GetLength(0); row++)
        {
            for (var col = 0; col < lightGrid.GetLength(1); col++)
            {
                if (new[] { 1, 2, 3, 7, 2026 }.Contains(lightGrid[row, col]))
                {
                    Console.WriteLine($"({row}, {col}): {lightGrid[row, col]}");
                }
            }
        }

        return lightsToPlace.First();
    }
}

// test
// 1,2 > 11,20
// 2,0 > 10,22
// 0,2 > 12,20
// 0,0 > 12,22
// row: 12 - row
// col: 22 - col

// run
// 36,27 > 47,30
// 7,9   > 29,59
// 31,36 > 56,35
// 30,26 > 46,36
// row: 20 + col
// col: 66 - row