namespace AdventOfCode2026.Day9b;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var grid = File.ReadLines(inputFile)
            .Select(l => l.ToCharArray())
            .ToArray();

        grid = FillTraces(grid);
        grid = GuessTraces(grid);
        PrintGrid(grid);
        var costs = CalculateCosts(grid);

        return costs;
    }

    char[][] FillTraces(char[][] grid)
    {
        var hasChanged = true;
        while (hasChanged)
        {
            hasChanged = false;
            for (var row = 0; row < grid.Length; row++)
            {
                for (var col = 0; col < grid[0].Length; col++)
                {
                    if (grid[row][col] == '.')
                    {
                        var potentialTraces = "|-F7LJ"
                          .Where(t => IsTraceAllowed(grid, row, col, t))
                          .ToArray();
                        if (potentialTraces.Length == 1)
                        {
                            grid[row][col] = potentialTraces[0];
                            hasChanged = true;
                        }
                    }
                }
            }
        }
        return grid;
    }

    char[][] GuessTraces(char[][] grid)
    {
        while (grid.SelectMany(c => c).Any(c => c == '.'))
        {
            for (var row = 0; row < grid.Length; row++)
            {
                for (var col = 0; col < grid[0].Length; col++)
                {
                    if (grid[row][col] == '.')
                    {
                        var potentialTraces = "|-F7LJ"
                          .Where(t => IsTraceAllowed(grid, row, col, t))
                          .ToArray();
                        var potentialGrids = new List<char[][]>();
                        foreach (var trace in potentialTraces)
                        {
                            if (potentialGrids.Count == 2)
                            {
                                break;
                            }
                            char[][] gridClone = [.. grid.Select(x => x.ToArray())];
                            gridClone[row][col] = trace;
                            gridClone = FillTraces(gridClone);
                            if (!HasInnerCycle(gridClone, row, col))
                            {
                                potentialGrids.Add(gridClone);
                            }
                        }
                        if (potentialGrids.Count == 1)
                        {
                            grid = potentialGrids[0];
                        }
                    }
                }
            }
        }

        return grid;
    }

    enum Direction
    {
        Up,
        Down,
        Left,
        Right,
        Unknown
    }

    bool HasInnerCycle(char[][] grid, int startRow, int startCol)
    {
        var row = startRow;
        var col = startCol;
        var direction = Direction.Unknown;
        var steps = 0;
        while (direction == Direction.Unknown || row != startRow || col != startCol)
        {
            switch (grid[row][col])
            {
                case 'F':
                    if (direction == Direction.Up)
                    {
                        col++;
                        direction = Direction.Right;
                    }
                    else
                    {
                        row++;
                        direction = Direction.Down;
                    }
                    break;
                case '7':
                    if (direction == Direction.Up)
                    {
                        col--;
                        direction = Direction.Left;
                    }
                    else
                    {
                        row++;
                        direction = Direction.Down;
                    }
                    break;
                case 'L':
                    if (direction == Direction.Down)
                    {
                        col++;
                        direction = Direction.Right;
                    }
                    else
                    {
                        row--;
                        direction = Direction.Up;
                    }
                    break;
                case 'J':
                    if (direction == Direction.Down)
                    {
                        col--;
                        direction = Direction.Left;
                    }
                    else
                    {
                        row--;
                        direction = Direction.Up;
                    }
                    break;
                case '-':
                    if (direction == Direction.Left)
                    {
                        col--;
                        direction = Direction.Left;
                    }
                    else
                    {
                        col++;
                        direction = Direction.Right;
                    }
                    break;
                case '|':
                    if (direction == Direction.Down)
                    {
                        row++;
                        direction = Direction.Down;
                    }
                    else
                    {
                        row--;
                        direction = Direction.Up;
                    }
                    break;
                case '.':
                    return false;
            }
            steps++;
        }
        var maxSteps = grid.SelectMany(c => c).Count(c => c != '#');
        return steps < maxSteps;
    }

    bool IsTraceAllowed(char[][] grid, int row, int col, char trace)
    {
        switch (trace)
        {
            case 'F':
                return IsUpNotAllowed() && IsLeftNotAllowed() && IsRightAllowed() && IsDownAllowed();
            case '7':
                return IsUpNotAllowed() && IsLeftAllowed() && IsRightNotAllowed() && IsDownAllowed();
            case 'L':
                return IsUpAllowed() && IsLeftNotAllowed() && IsRightAllowed() && IsDownNotAllowed();
            case 'J':
                return IsUpAllowed() && IsLeftAllowed() && IsRightNotAllowed() && IsDownNotAllowed();
            case '-':
                return IsUpNotAllowed() && IsLeftAllowed() && IsRightAllowed() && IsDownNotAllowed(); ;
            case '|':
                return IsUpAllowed() && IsLeftNotAllowed() && IsRightNotAllowed() && IsDownAllowed();
            default:
                return false;
        }

        bool IsUpAllowed()
        {
            return row > 0 && ".|F7".Contains(grid[row - 1][col]);
        }

        bool IsUpNotAllowed()
        {
            return row == 0 || "#.J-L".Contains(grid[row - 1][col]);
        }

        bool IsLeftAllowed()
        {
            return col > 0 && ".-FL".Contains(grid[row][col - 1]);
        }

        bool IsLeftNotAllowed()
        {
            return col == 0 || "#.|J7".Contains(grid[row][col - 1]);
        }

        bool IsRightAllowed()
        {
            return col < grid[0].Length - 1 && ".-J7".Contains(grid[row][col + 1]);
        }

        bool IsRightNotAllowed()
        {
            return col == grid[0].Length - 1 || "#.|FL".Contains(grid[row][col + 1]);
        }

        bool IsDownAllowed()
        {
            return row < grid.Length - 1 && ".|JL".Contains(grid[row + 1][col]);
        }

        bool IsDownNotAllowed()
        {
            return row == grid.Length - 1 || "#.-F7".Contains(grid[row + 1][col]);
        }
    }

    void PrintGrid(char[][] grid)
    {
        for (var row = 0; row < grid.Length; row++)
        {
            Console.WriteLine(grid[row]);
        }
    }

    long CalculateCosts(char[][] grid)
    {
        var costPerTrace = new Dictionary<char, int>
        {
            ['.'] = 0,
            ['#'] = 0,
            ['|'] = 2,
            ['-'] = 3,
            ['F'] = 5,
            ['7'] = 7,
            ['L'] = 11,
            ['J'] = 13,
        };

        var costs = 0L;
        for (var row = 0; row < grid.Length; row++)
        {
            for (var col = 0; col < grid[0].Length; col++)
            {
                costs += costPerTrace[grid[row][col]] * (1 + row + 1000 * col);
            }
        }

        return costs;
    }
}
