namespace AdventOfCode2026.Day9a;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var grid = File.ReadLines(inputFile)
            .Select(l => l.ToCharArray())
            .ToArray();

        FillTraces();
        PrintGrid();
        var costs = CalculateCosts();

        return costs;

        void FillTraces()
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
                              .Where(t => IsTraceAllowed(row, col, t))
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
        }

        bool IsTraceAllowed(int row, int col, char trace)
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

        void PrintGrid()
        {
            for (var row = 0; row < grid.Length; row++)
            {
                Console.WriteLine(grid[row]);
            }
        }

        long CalculateCosts()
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
}