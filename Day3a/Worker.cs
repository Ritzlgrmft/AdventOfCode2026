namespace AdventOfCode2026.Day3a;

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
                    for (var col2 = col + 1; col2 < maxCol; col2++)
                    {
                        if (map[row][col2] == '#'
                            && row + (col2 - col) < maxRow
                            && map[row + (col2 - col)][col] == '#'
                            && map[row + (col2 - col)][col2] == '#')
                        {
                            squares++;
                        }
                    }
                }
            }
        }
        return squares;
    }
}
