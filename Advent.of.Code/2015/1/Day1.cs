using Advent.of.Code.Attributes;

namespace Advent.of.Code._2015
{
    /// <summary>
    /// Day Link: https://adventofcode.com/2015/day/1
    /// </summary>
    [Advent("Not Quite Lisp", Difficulty.Easy)]
    internal sealed class Day1 : Day
    {
        protected override object? Part1(string[] input)
        {
            var floor = 0;
            var s = input[0];
            foreach (char c in s)
            {
                if (c == '(')
                {
                    floor++;
                }
                if (c == ')')
                {
                    floor--;
                }
            }

            return floor;
        }
        protected override object? Part2(string[] input)
        {
            var floor = 0;
            var index = 1;
            var s = input[0];
            foreach (char c in s)
            {
                if (c == '(')
                {
                    floor++;
                }
                if (c == ')')
                {
                    floor--;
                }
                if (floor == -1)
                {
                    break;
                }
                index++;
            }
            return index;
        }
    }
}
