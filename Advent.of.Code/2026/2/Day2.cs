using Advent.of.Code.Attributes;

namespace Advent.of.Code._2026
{
    /// <summary>
    /// Day Link: https://adventofcode.com/2026/day/2
    /// </summary>
    [Advent("Fulminating Farmland", Difficulty.Easy)]
    internal sealed class Day2 : Day
    {
        protected override object? Part1(string[] input)
        {
            var program = input[0];
            const string waypoints = "roygbv";
            var totalDistance = 0;
            var currentPos = waypoints.IndexOf('r');

            foreach (var letter in program)
            {
                var target = waypoints.IndexOf(letter);
                var distance = (target - currentPos + 6) % 6;
                if (distance == 0)
                {
                    distance = 6;
                }
                totalDistance += distance;
                currentPos = target;
            }

            return totalDistance;
        }
        protected override object? Part2(string[] input)
        {
            var program = input[0];
            const string waypoints = "roygbv";

            // How many of each colour are left to use.
            var remaining = new int[6];
            foreach (var letter in program)
            {
                remaining[waypoints.IndexOf(letter)]++;
            }

            var totalDistance = 0;
            var currentPos = waypoints.IndexOf('r');
            for (int move = 0; move < program.Length; move++)
            {
                // Try the furthest move first: 6, then 5, down to 1.
                for (int distance = 6; distance >= 1; distance--)
                {
                    var target = (currentPos + distance) % 6;
                    if (remaining[target] > 0)
                    {
                        remaining[target]--;
                        totalDistance += distance;
                        currentPos = target;
                        break;
                    }
                }
            }

            return totalDistance;
        }   
    }
}
