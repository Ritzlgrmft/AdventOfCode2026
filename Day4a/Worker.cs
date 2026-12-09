namespace AdventOfCode2026.Day4a;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var barCodes = File.ReadLines(inputFile).ToArray();

        var instructions = 0;
        foreach (var barCode in barCodes)
        {
            var pattern = FindPattern(barCode, string.Empty);
            if (pattern != null)
            {
                instructions += pattern.Length;
            }
        }

        return instructions;
    }

    private static bool IsValidPattern(string barCode, string pattern)
    {
        for (var i = 0; i < Math.Min(barCode.Length, pattern.Length); i++)
        {
            if (barCode[i] != '?' && barCode[i] != pattern[i])
            {
                return false;
            }
        }
        return pattern.Length >= barCode.Length || IsValidPattern(barCode[pattern.Length..], pattern);
    }

    private static string? FindPattern(string barCode, string pattern)
    {
        var nextCode = barCode[pattern.Length];
        if (nextCode == '?')
        {
            string? validPattern = null;
            foreach (var c in "roygbv")
            {
                var newPattern = pattern + c;
                var newValidPattern = IsValidPattern(barCode, newPattern) ? newPattern : FindPattern(barCode, newPattern);
                if (newValidPattern != null && (validPattern == null || newValidPattern.Length < validPattern.Length))
                {
                    validPattern = newValidPattern;
                }
            }
            return validPattern;
        }
        else
        {
            var newPattern = pattern + nextCode;
            return IsValidPattern(barCode, newPattern) ? newPattern : FindPattern(barCode, newPattern);
        }
    }
}
