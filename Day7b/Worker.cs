using Microsoft.Z3;

namespace AdventOfCode2026.Day7b;

public class Worker : IWorker
{
    public long DoWork(string inputFile)
    {
        using Context ctx = new();
        using Solver solver = ctx.MkSolver();

        var points = new Dictionary<string, (RealExpr x, RealExpr y)>();
        foreach (var line in File.ReadLines(inputFile))
        {
            var lineParts = line.Split(", ".ToCharArray());
            if (lineParts[2] == "at")
            {
                if (!points.ContainsKey(lineParts[0]))
                {
                    points.Add(lineParts[0], (ctx.MkRealConst(lineParts[0] + "x"), ctx.MkRealConst(lineParts[0] + "y")));
                }

                var x = int.Parse(lineParts[3]);
                var y = int.Parse(lineParts[4]);

                solver.Add(ctx.MkEq(points[lineParts[0]].x, ctx.MkReal(x)));
                solver.Add(ctx.MkEq(points[lineParts[0]].y, ctx.MkReal(y)));
            }
            else if (lineParts[4] == "from")
            {
                if (!points.ContainsKey(lineParts[0]))
                {
                    points.Add(lineParts[0], (ctx.MkRealConst(lineParts[0] + "x"), ctx.MkRealConst(lineParts[0] + "y")));
                }
                if (!points.ContainsKey(lineParts[5]))
                {
                    points.Add(lineParts[5], (ctx.MkRealConst(lineParts[5] + "x"), ctx.MkRealConst(lineParts[5] + "y")));
                }

                var x = int.Parse(lineParts[2]);
                var y = int.Parse(lineParts[3]);

                solver.Add(ctx.MkEq(points[lineParts[5]].x + ctx.MkReal(x), points[lineParts[0]].x));
                solver.Add(ctx.MkEq(points[lineParts[5]].y + ctx.MkReal(y), points[lineParts[0]].y));
            }
            else if (lineParts[2] == "between")
            {
                if (!points.ContainsKey(lineParts[0]))
                {
                    points.Add(lineParts[0], (ctx.MkRealConst(lineParts[0] + "x"), ctx.MkRealConst(lineParts[0] + "y")));
                }
                if (!points.ContainsKey(lineParts[3]))
                {
                    points.Add(lineParts[3], (ctx.MkRealConst(lineParts[3] + "x"), ctx.MkRealConst(lineParts[3] + "y")));
                }
                if (!points.ContainsKey(lineParts[5]))
                {
                    points.Add(lineParts[5], (ctx.MkRealConst(lineParts[5] + "x"), ctx.MkRealConst(lineParts[5] + "y")));
                }

                solver.Add(ctx.MkEq(points[lineParts[3]].x + points[lineParts[5]].x, 2 * points[lineParts[0]].x));
                solver.Add(ctx.MkEq(points[lineParts[3]].y + points[lineParts[5]].y, 2 * points[lineParts[0]].y));
            }
            else
            {
                Console.Error.WriteLine($"Unknown instruction: {line}");
            }
        }

        if (solver.Check() != Status.SATISFIABLE)
        {
            Console.Error.WriteLine("Cannot solve model");
            foreach (var c in solver.UnsatCore)
            {
                Console.Error.WriteLine(c);
            }
        }
        else
        {
            var x = solver.Model.Evaluate(points["X"].x);
            var y = solver.Model.Evaluate(points["X"].y);

            Console.WriteLine($"{x},{y}");
        }

        return 0;
    }

}