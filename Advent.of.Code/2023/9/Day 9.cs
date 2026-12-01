using Advent.of.Code.Attributes;

namespace Advent.of.Code._2023
{
    /// <summary>
    /// Day Link: https://adventofcode.com/2023/day/9
    /// </summary>
    [Advent("Mirage Maintenance", Difficulty.Easy)]
    internal sealed class Day9 : Day
    {
        static int NextTerm(IEnumerable<int> arr)
        {
            var reduced = arr.Zip(arr.Skip(1), (a, b) => b - a);

            if (reduced.Distinct().Count() == 1)
                return reduced.First();

            return reduced.Last() + NextTerm(reduced);
        }

        static List<int[]> ReadSequences()
        {
            return File.ReadAllLines("C:\\Users\\micha\\Desktop\\Programming\\.repo\\Advent.of.Code\\Advent.of.Code\\Data\\2023\\day_9_input.txt")
                      .Select(l => l.Trim().Split(' ').Select(n => int.Parse(n)).ToArray()).ToList();
        }

        protected override object? Part1(string[] input)
        {
            var arrs = ReadSequences();

            return arrs.Select(arr => arr.Last() + NextTerm(arr)).Sum();
        }

        protected override object? Part2(string[] input)
        {
            var arrs = ReadSequences();

            return arrs.Select(a => a.Reverse()).Select(arr => arr.Last() + NextTerm(arr)).Sum();
        }
    }
}
