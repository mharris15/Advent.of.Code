using Advent.of.Code.Attributes;

namespace Advent.of.Code._2026
{
    /// <summary>
    /// Day Link: https://adventofcode.com/2026/day/1
    /// </summary>
    [Advent("Dusty Shed", Difficulty.Easy)]
    internal sealed class Day1 : Day
    {

        protected override object? Part1(string[] input)
        {
            var commonIds = CountIds(input);
            return MultiplyMostCommon(commonIds, 3);
        }
        protected override object? Part2(string[] input)
        {
            var commonIds = CountIds(input);
            return MultiplyLeastCommon(commonIds, 3);
        }

        /// <summary>
        /// Counts the number of times each id appears in the input.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private static Dictionary<int, int> CountIds(string[] input)
        {
            var counts = new Dictionary<int, int>();
            foreach (var line in input)
            {
                var id = int.Parse(line);
                if (counts.ContainsKey(id))
                {
                    counts[id]++;
                }
                else
                {
                    counts.Add(id, 1);
                }
            }
            return counts;
        }

        /// <summary>
        ///  Find the nth most common ids and multiply them together
        /// </summary>
        /// <param name="counts"></param>
        /// <param name="howMany"></param>
        /// <returns></returns>
        private static long MultiplyMostCommon(Dictionary<int, int> counts, int howMany)
        {
            var remaining = new Dictionary<int, int>(counts);
            long answer = 1;
            for (int i = 0; i < howMany; i++)
            {
                var mostCommon = remaining.MaxBy(x => x.Value);
                remaining.Remove(mostCommon.Key);
                answer *= mostCommon.Key;
            }
            return answer;
        }

        /// <summary>
        ///  Find the nth least common ids and multiply them together
        /// </summary>
        /// <param name="counts"></param>
        /// <param name="howMany"></param>
        /// <returns></returns>
        private static long MultiplyLeastCommon(Dictionary<int, int> counts, int howMany)
        {
            var remaining = new Dictionary<int, int>(counts);
            long answer = 1;
            for (int i = 0; i < howMany; i++)
            {
                var leastCommon = remaining.MinBy(x => x.Value);
                remaining.Remove(leastCommon.Key);
                answer *= leastCommon.Key;
            }
            return answer;
        }

    }
}
