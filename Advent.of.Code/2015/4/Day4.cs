using System.Security.Cryptography;
using System.Text;
using Advent.of.Code.Attributes;

namespace Advent.of.Code._2015
{
    /// <summary>
    /// Day Link: https://adventofcode.com/2015/day/4
    /// </summary>
    [Advent("The Ideal Stocking Stuffer", Difficulty.Hard)]
    internal sealed class Day4 : Day
    {
        protected override object? Part1(string[] input)
        {
            MD5 md5 = MD5.Create();
            var key = "iwrupvqb";
            int count = 0;

            bool isSolved = false;

            while (!isSolved)
            {
                var inputBytes = Encoding.ASCII.GetBytes(String.Format(key + count));
                var hash = md5.ComputeHash(inputBytes);

                if (hash[0] == 0 && hash[1] == 0 && hash[2] == 0) // Part 1: hash[2] < 10)
                {
                    break;
                }
                count++;
            }

            return count;
        }
        protected override object? Part2(string[] input)
        {
            return null;
        }
    }
}
