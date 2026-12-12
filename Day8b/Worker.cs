using System.Text;

namespace AdventOfCode2026.Day8b;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        var lines = File.ReadLines(inputFile).ToArray();
        var seed = lines[0].Split(": ")[1];
        var passwordStart = 100000000000000L + int.Parse(lines[1].Split(": ")[1]);
        var passwordLength = int.Parse(lines[2].Split(": ")[1]);

        var password = new StringBuilder(passwordLength);
        for (var p = passwordStart - 1; p < passwordStart - 1 + passwordLength; p++)
        {
            password.Append(CharAt(seed, p));
        }

        Console.WriteLine(password);
        return 0;
    }

    // The password starts as the seed. Step n (n = 1, 2, ...) appends the n characters
    // starting at index n - 1, reversed. So block n starts at seed.Length + (n - 1) * n / 2,
    // and its k-th character is a copy of the character at index 2n - 2 - k.
    // Follow those copies back until the index lies inside the seed.
    private static char CharAt(string seed, long p)
    {
        long seedLength = seed.Length;
        while (p >= seedLength)
        {
            // m: position after the seed
            var m = p - seedLength;
            // n: which block m is in
            // We need the largest n whose block starts at or before m, 
            // that is (n−1)*n/2 <= m. Rearranging gives n² − n − 2m <= 0, 
            // and the quadratic formula gives n <= (1 + √(1 + 8m)) / 2
            // Casting to long rounds that down, which gives the block number
            var n = (long)((1 + Math.Sqrt(1 + 8.0 * m)) / 2);
            // Math.Sqrt works with double, which has about 15–16 significant digits. 
            // With m around 10¹⁴, the result can be off by one. 
            // These loops fix that using exact long arithmetic. 
            // Afterwards n is the right block: it starts at or before m, and the next block starts after m. 
            // Normally neither loop does anything, or it runs once.
            while ((n - 1) * n / 2 > m) n--;
            while (n * (n + 1) / 2 <= m) n++;
            // k: offset inside the block
            var k = m - (n - 1) * n / 2;
            // the previous block starts at n-1 and has length n
            // therefore its indexes are n-1, n, ..., n-1 + n-1
            // The character at p is the same as the character at 2n − 2 − k, 
            // so the code moves p there. This new position is always earlier in the password.
            p = 2 * n - 2 - k;
        }
        return seed[(int)p];
    }
}
