using System.Diagnostics;

namespace Advent.of.Code
{
    /// <summary>
    /// Base class for every puzzle. A day returns its answers; printing and timing happen here.
    /// </summary>
    public abstract class Day
    {
        public void Run(string[] input)
        {
            Console.WriteLine("======================");
            Console.WriteLine("Solution");

            var stopwatch = Stopwatch.StartNew();
            var part1Answer = Part1(input);
            var part1Time = stopwatch.ElapsedMilliseconds;
            Console.WriteLine($"Part 1: {part1Answer ?? "not solved"}");

            stopwatch.Restart();
            var part2Answer = Part2(input);
            var part2Time = stopwatch.ElapsedMilliseconds;
            Console.WriteLine($"Part 2: {part2Answer ?? "not solved"}");

            Console.WriteLine("======================");
            Console.WriteLine("Elapsed Time");
            Console.WriteLine($"Part 1 executed in: {part1Time} ms");
            Console.WriteLine($"Part 2 executed in: {part2Time} ms");
        }

        /// <summary>Returns the answer to part 1, or null if it is not solved yet.</summary>
        protected virtual object? Part1(string[] input) => null;

        /// <summary>Returns the answer to part 2, or null if it is not solved yet.</summary>
        protected virtual object? Part2(string[] input) => null;
    }
}
