using Advent.of.Code.Services;

namespace Advent.of.Code
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (!TryGetYearAndDay(args, out int year, out int day))
            {
                Console.WriteLine("Usage: dotnet run -- <year> <day>");
                Console.WriteLine("Example: dotnet run -- 2024 8");
                Console.WriteLine("With no arguments, today's puzzle runs during December 1-25.");
                return 1;
            }

            Console.WriteLine("======================");
            Console.WriteLine($"Year: {year}");
            Console.WriteLine($"Day: {day}");

            AdventOfCodeUtility.Initialize(year, day);
            AdventOfCodeUtility.Execute();

            Console.WriteLine("======================");
            return 0;
        }

        private static bool TryGetYearAndDay(string[] args, out int year, out int day)
        {
            if (args.Length == 2)
            {
                bool yearParsed = int.TryParse(args[0], out year);
                bool dayParsed = int.TryParse(args[1], out day);
                return yearParsed && dayParsed;
            }

            DateTime today = DateTime.Today;
            year = today.Year;
            day = today.Day;
            return args.Length == 0 && today.Month == 12 && today.Day <= 25;
        }
    }
}
