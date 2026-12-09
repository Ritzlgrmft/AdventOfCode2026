namespace AdventOfCode2026.Day4b;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var barCode = string.Concat(File.ReadLines(inputFile));

        return ShortestPatternLength(barCode);
    }

    /**
     * The shortest pattern is the smallest length whose repetition matches every known (non-'?') 
     * character; any '?' can take whatever colour the pattern needs at that position.
     *
     * example: with length==3, the instructions on positions 0, 3, 6, ... must all be the same colour (or '?'), 
     * and the instructions on positions 1, 4, 7, ... must all be the same colour (or '?'), 
     * and the instructions on positions 2, 5, 8, ... must all be the same colour (or '?').
     */
    private static int ShortestPatternLength(string barCode)
    {
        for (var length = 1; length < barCode.Length; length++)
        {
            if (FitsLength(barCode, length))
            {
                return length;
            }
        }
        return barCode.Length;
    }

    /**
     * Positions that are a multiple of `patternLength` apart must hold the same colour, 
     * unless one of them is '?'.
     */
    private static bool FitsLength(string barCode, int patternLength)
    {
        for (var start = 0; start < patternLength; start++)
        {
            var expected = '?';
            for (var i = start; i < barCode.Length; i += patternLength)
            {
                if (barCode[i] == '?')
                {
                    // '?' is alway fine
                }
                else if (expected == '?')
                {
                    expected = barCode[i];
                }
                else if (barCode[i] != expected)
                {
                    return false;
                }
            }
        }
        return true;
    }
}
