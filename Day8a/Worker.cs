namespace AdventOfCode2026.Day8a;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var lines = File.ReadLines(inputFile).ToArray();
        var seed = lines[0].Split(": ")[1];
        var passwordStart = int.Parse(lines[1].Split(": ")[1]);
        var passwordLength = int.Parse(lines[2].Split(": ")[1]);

        var password = seed;
        for (var n = 1; password.Length < passwordStart + passwordLength; n++)
        {
            password += new string(password.Substring(n - 1, n).Reverse().ToArray());
        }

        Console.WriteLine(password.Substring(passwordStart - 1, passwordLength));
        return 0;
    }
}