namespace AdventOfCode2026.Day3b;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var map = File.ReadLines(inputFile).ToArray();
        var maxCol = map[0].Length;
        var maxRow = map.Length;

        var squares = 0;
        for (var row = 0; row < maxRow; row++)
        {
            for (var col = 0; col < maxCol; col++)
            {
                if (map[row][col] == '#')
                {
                    for (var dRow = 0; dRow < maxRow - row; dRow++)
                    {
                        for (var dCol = 1; dCol < maxCol - col; dCol++)
                        {
                            var row2 = row + dRow;
                            var col2 = col + dCol;
                            if (row2 < maxRow && col2 < maxCol && map[row2][col2] == '#')
                            {
                                var row3 = row + dCol;
                                var col3 = col - dRow;
                                var row4 = row3 + dRow;
                                var col4 = col3 + dCol;
                                if (row3 < maxRow && col3 >= 0 && col3 < maxCol && row4 < maxRow && col4 < maxCol
                                    && map[row3][col3] == '#'
                                    && map[row4][col4] == '#')
                                {
                                    squares++;
                                }
                            }
                        }
                    }
                }
            }
        }
        return squares;
    }
}
