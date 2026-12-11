namespace AdventOfCode2026.Day7a;

public class Worker : IWorker
{
    record Instruction(string Type, int Row, int Col, string Text, List<string> Dependencies, bool Resolved);

    public long DoWork(string inputFile)
    {
        var instructions = new Dictionary<string, Instruction>();
        foreach (var line in File.ReadLines(inputFile))
        {
            var lineParts = line.Split(", ".ToCharArray());
            if (lineParts[2] == "at")
            {
                instructions[lineParts[0]] = new Instruction(lineParts[2], int.Parse(lineParts[3]), int.Parse(lineParts[4]), line, null, true);
            }
            else if (lineParts[4] == "from")
            {
                instructions[lineParts[0]] = new Instruction(lineParts[4], int.Parse(lineParts[2]), int.Parse(lineParts[3]), line, [lineParts[5]], false);
            }
            else if (lineParts[2] == "between")
            {
                instructions[lineParts[0]] = new Instruction(lineParts[2], -1, -1, line, [lineParts[3], lineParts[5]], false);
            }
            else
            {
                Console.Error.WriteLine($"Unknown instruction: {line}");
            }
        }

        while (instructions["SHOVEL"].Resolved == false)
        {
            foreach (var (name, instruction) in instructions.Where(kv => kv.Value.Resolved == false).ToList())
            {
                if (instruction.Dependencies.All(d => instructions.ContainsKey(d) && instructions[d].Resolved))
                {
                    if (instruction.Type == "from")
                    {
                        var resolved = instruction with
                        {
                            Row = instruction.Row + instructions[instruction.Dependencies[0]].Row,
                            Col = instruction.Col + instructions[instruction.Dependencies[0]].Col,
                            Resolved = true
                        };
                        instructions[name] = resolved;
                        Console.WriteLine($"{name} resolved to {resolved.Row},{resolved.Col}");
                    }
                    else if (instruction.Type == "between")
                    {
                        var resolved = instruction with
                        {
                            Row = (instructions[instruction.Dependencies[0]].Row + instructions[instruction.Dependencies[1]].Row) / 2,
                            Col = (instructions[instruction.Dependencies[0]].Col + instructions[instruction.Dependencies[1]].Col) / 2,
                            Resolved = true
                        };
                        instructions[name] = resolved;
                        Console.WriteLine($"{name} resolved to {resolved.Row},{resolved.Col}");
                    }
                }
            }
        }
        Console.WriteLine($"{instructions["SHOVEL"].Row},{instructions["SHOVEL"].Col}");

        return 0;
    }
}