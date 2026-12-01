using Advent.of.Code.Attributes;

namespace Advent.of.Code._2023
{
    /// <summary>
    /// Day Link: https://adventofcode.com/2023/day/12
    /// </summary>
    [Advent("Hot Springs", Difficulty.Medium)]
    internal sealed class Day12 : Day
    {
        protected override object? Part1(string[] input)
        {
            foreach (string line in input)
            {
                var parts = line.Split(" ");

                var damagedSprings = parts[1].Split(",").Select(a => int.Parse(a)).ToArray();
            }

            return null;
        }
        protected override object? Part2(string[] input)
        {
            return null;
        }
    }
}
