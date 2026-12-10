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
            int currentCell, nextCell;
            if (startRow == 0 && startCol == 0)
            {
                currentCell = lights2To3Connections.First().Key;
                nextCell = lights2To3Connections[currentCell].First();
            }
            else
            {
                currentCell = connections[lightGrid[startRow - 1, startCol]].First(c => !lightGrid.Cast<int>().Contains(c));
                nextCell = connections[lightGrid[startRow - 1, startCol + 1]].First(c => !lightGrid.Cast<int>().Contains(c));
            }
            lightGrid[startRow, startCol] = currentCell;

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
            currentCell = nextCell;
            nextCell = lights2To3Connections[nextCell].First(c => !lightGrid.Cast<int>().Contains(c));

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
            currentCell = nextCell;
            nextCell = lights2To3Connections[nextCell].First(c => !lightGrid.Cast<int>().Contains(c));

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
            currentCell = nextCell;
            nextCell = lights2To3Connections[nextCell].First(c => !lightGrid.Cast<int>().Contains(c));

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

        (int row1, int col1) = FindCoordinates(lightGrid, 1);
        (int row2, int col2) = FindCoordinates(lightGrid, 2);
        (int row3, int col3) = FindCoordinates(lightGrid, 3);
        var (rowTarget, colTarget) = FindCoordinates(lightGrid, 2026);

        long x1 = 47, y1 = 30;
        long x2 = 29, y2 = 59;
        long x3 = 56, y3 = 35;

        bool[] bools = [false, true];
        foreach (var swapAxes in bools)
            foreach (var mirrorVertical in bools)
                foreach (var mirrorHorizontal in bools)
                {
                    var (newRow1, newCol1) = ChangeOrientation(row1, col1, swapAxes, mirrorVertical, mirrorHorizontal);
                    var (newRow2, newCol2) = ChangeOrientation(row2, col2, swapAxes, mirrorVertical, mirrorHorizontal);
                    var (newRow3, newCol3) = ChangeOrientation(row3, col3, swapAxes, mirrorVertical, mirrorHorizontal);

                    bool match2 = (newRow2 - newRow1) == x2 - x1 && (newCol2 - newCol1) == y2 - y1;
                    bool match3 = (newRow3 - newRow1) == x3 - x1 && (newCol3 - newCol1) == y3 - y1;

                    if (match2 && match3)
                    {
                        var (newRowTarget, newColTarget) = ChangeOrientation(rowTarget, colTarget, swapAxes, mirrorVertical, mirrorHorizontal);
                        long finalX = x1 + (newRowTarget - newRow1);
                        long finalY = y1 + (newColTarget - newCol1);
                        Console.WriteLine($"{finalX},{finalY}");
                    }
                }

        return 0;
    }

    private static (int row, int col) FindCoordinates(int[,] lightGrid, int light)
    {
        for (var row = 0; row < lightGrid.GetLength(0); row++)
        {
            for (var col = 0; col < lightGrid.GetLength(1); col++)
            {
                if (lightGrid[row, col] == light)
                    return (row, col);
            }

        }
        return (-1, -1);
    }

    private static (int row, int col) ChangeOrientation(int row, int col, bool swapAxes, bool mirrorVertical, bool mirrorHorizontal)
    {
        var newRow = mirrorVertical ? -row : row;
        var newCol = mirrorHorizontal ? -col : col;
        return swapAxes ? (newCol, newRow) : (newRow, newCol);
    }
}