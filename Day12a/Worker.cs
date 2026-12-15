namespace AdventOfCode2026.Day12a;

public class Worker : IWorker
{
    const int North = 0, East = 1, South = 2, West = 3;
    const long Unreachable = long.MaxValue;
    const int Expansions = 8;

    // Row/column offset for leaving a block through the given side.
    static readonly (int Row, int Col)[] SideOffsets = [(-1, 0), (0, 1), (1, 0), (0, -1)];

    public long DoWork(string inputFile)
    {
        var rooms = ParseRooms(File.ReadAllLines(inputFile));

        // Every block (a room expanded to some depth) is reduced to the shortest distances
        // between its four sides. Depth 0 is the mundane room itself.
        var distances = rooms.ToDictionary(r => r.Key, r => GetMundaneDistances(r.Value.Mundane));

        // Depth 1 is room T's recursive grid deployed in mundane mode, every expansion adds one more depth.
        for (var depth = 1; depth <= Expansions + 1; depth++)
        {
            var previous = distances;
            distances = rooms.ToDictionary(r => r.Key, r => GetBlockDistances(r.Value.Recursive, previous));
        }

        return distances['T'][West, East];
    }

    static Dictionary<char, (string[] Recursive, string[] Mundane)> ParseRooms(string[] lines)
    {
        var rooms = new Dictionary<char, (string[] Recursive, string[] Mundane)>();
        var i = 0;
        while (i < lines.Length)
        {
            if (!lines[i].StartsWith("Room"))
            {
                i++;
                continue;
            }
            var name = lines[i][6];
            i += 2;
            var recursive = lines.Skip(i).TakeWhile(l => l.Length > 0).ToArray();
            i += recursive.Length + 1;
            var mundane = lines.Skip(i).TakeWhile(l => l.Length > 0).ToArray();
            i += mundane.Length;
            rooms[name] = (recursive, mundane);
        }
        return rooms;
    }

    // Steps between the doors of a mundane room. Each wall has exactly one door, in its centre.
    static long[,] GetMundaneDistances(string[] mundane)
    {
        var size = mundane.Length;
        var center = size / 2;
        (int Row, int Col)[] doors = [(0, center), (center, size - 1), (size - 1, center), (center, 0)];

        var result = new long[4, 4];
        for (var from = 0; from < 4; from++)
        {
            var steps = new int[size, size];
            for (var row = 0; row < size; row++)
                for (var col = 0; col < size; col++)
                    steps[row, col] = -1;

            var queue = new Queue<(int Row, int Col)>();
            steps[doors[from].Row, doors[from].Col] = 0;
            queue.Enqueue(doors[from]);
            while (queue.Count != 0)
            {
                var (row, col) = queue.Dequeue();
                foreach (var (dRow, dCol) in SideOffsets)
                {
                    var nextRow = row + dRow;
                    var nextCol = col + dCol;
                    if (nextRow >= 0 && nextRow < size && nextCol >= 0 && nextCol < size
                        && mundane[nextRow][nextCol] == '.' && steps[nextRow, nextCol] < 0)
                    {
                        steps[nextRow, nextCol] = steps[row, col] + 1;
                        queue.Enqueue((nextRow, nextCol));
                    }
                }
            }

            for (var to = 0; to < 4; to++)
            {
                var stepsToDoor = steps[doors[to].Row, doors[to].Col];
                result[from, to] = stepsToDoor < 0 ? Unreachable : stepsToDoor;
            }
        }
        return result;
    }

    // Distances between the sides of a block whose sub-blocks are laid out by the recursive grid.
    // Nodes are (sub-block row, sub-block col, side); crossing from one sub-block to its neighbour costs one step.
    static long[,] GetBlockDistances(string[] grid, Dictionary<char, long[,]> subBlockDistances)
    {
        var size = grid.Length;
        var result = new long[4, 4];
        for (var from = 0; from < 4; from++)
        {
            var steps = new long[size, size, 4];
            for (var row = 0; row < size; row++)
                for (var col = 0; col < size; col++)
                    for (var side = 0; side < 4; side++)
                        steps[row, col, side] = Unreachable;

            var queue = new PriorityQueue<(int Row, int Col, int Side), long>();
            for (var row = 0; row < size; row++)
            {
                for (var col = 0; col < size; col++)
                {
                    if (IsOnEdge(row, col, from, size))
                    {
                        steps[row, col, from] = 0;
                        queue.Enqueue((row, col, from), 0);
                    }
                }
            }

            while (queue.TryDequeue(out var node, out var distance))
            {
                if (distance > steps[node.Row, node.Col, node.Side])
                {
                    continue;
                }

                // Walk through the sub-block to one of its other sides.
                var inner = subBlockDistances[grid[node.Row][node.Col]];
                for (var side = 0; side < 4; side++)
                {
                    if (side != node.Side && inner[node.Side, side] != Unreachable)
                    {
                        Relax(steps, queue, (node.Row, node.Col, side), distance + inner[node.Side, side]);
                    }
                }

                // Step through the door into the neighbouring sub-block.
                var nextRow = node.Row + SideOffsets[node.Side].Row;
                var nextCol = node.Col + SideOffsets[node.Side].Col;
                if (nextRow >= 0 && nextRow < size && nextCol >= 0 && nextCol < size)
                {
                    Relax(steps, queue, (nextRow, nextCol, (node.Side + 2) % 4), distance + 1);
                }
            }

            for (var to = 0; to < 4; to++)
            {
                var best = Unreachable;
                for (var row = 0; row < size; row++)
                    for (var col = 0; col < size; col++)
                        if (IsOnEdge(row, col, to, size))
                            best = Math.Min(best, steps[row, col, to]);
                result[from, to] = best;
            }
        }
        return result;
    }

    static void Relax(long[,,] steps, PriorityQueue<(int Row, int Col, int Side), long> queue, (int Row, int Col, int Side) node, long distance)
    {
        if (distance < steps[node.Row, node.Col, node.Side])
        {
            steps[node.Row, node.Col, node.Side] = distance;
            queue.Enqueue(node, distance);
        }
    }

    static bool IsOnEdge(int row, int col, int side, int size) => side switch
    {
        North => row == 0,
        East => col == size - 1,
        South => row == size - 1,
        _ => col == 0,
    };
}
