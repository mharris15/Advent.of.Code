using Advent.of.Code.Attributes;

namespace Advent.of.Code._2023
{
    /// <summary>
    /// Day Link: https://adventofcode.com/2023/day/1
    /// </summary>
    [Advent("Trebuchet?!", Difficulty.Easy)]
    internal sealed class Day1 : Day
    {
        protected override object? Part1(string[] input)
        {
            int CalibrationValue = 0;
            foreach (string line in input)
            {
                List<char> calibrationValues = line.Where(char.IsDigit).ToList();
                CalibrationValue += (10 * int.Parse(calibrationValues[0].ToString())) + int.Parse(calibrationValues[calibrationValues.Count - 1].ToString());
            }
            return CalibrationValue;
        }
        protected override object? Part2(string[] input)
        {
            int CalibrationValue = 0;
            foreach (string line in input)
            {
                string UpdatedLine = line.Replace("one", "o1e").Replace("two", "t2o").Replace("three", "t3e").Replace("four", "f4r").Replace("five", "f5e").Replace("six", "s6x").Replace("seven", "s7n").Replace("eight", "e8t").Replace("nine", "n9e");
                List<char> calibrationValues = UpdatedLine.Where(char.IsDigit).ToList();

                CalibrationValue += (10 * int.Parse(calibrationValues[0].ToString())) + int.Parse(calibrationValues[calibrationValues.Count - 1].ToString());
            }
            return CalibrationValue;
        }
    }
}
