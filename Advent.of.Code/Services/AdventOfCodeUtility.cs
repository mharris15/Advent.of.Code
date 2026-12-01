#pragma warning disable CS8618
namespace Advent.of.Code.Services
{
    public static class AdventOfCodeUtility
    {
        private static readonly AdventOfCodeService service = new();
        private static int _year;
        private static int _day;
        private static string _filePath;

        public static string GetFilePath(int year, int day)
        {
            string solutionDirectory = GetSolutionDirectory();
            string directoryPath = Path.Combine(solutionDirectory, year.ToString(), day.ToString());
            return Path.Combine(directoryPath, "input.txt");
        }

        public static async Task WriteNewDayFile(int year, int day, string filePath)
        {
            if (!File.Exists(filePath))
            {
                string day_input = await service.GetInputForDayAsync(year, day);
                await File.WriteAllTextAsync(filePath, day_input);
            }
        }
        public static string[] ReadText(string filePath) => File.ReadAllLines(filePath).Where(x => x != "").ToArray();

        public static string GetSolutionDirectory()
        {
            string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            DirectoryInfo directory = new(currentDirectory);

            while (directory != null && directory.Name != "Advent.of.Code")
            { directory = directory.Parent!; }
            return directory?.FullName!;
        }

        public static void Execute() => service.RunDay(_year, _day, ReadText(_filePath));
        public static void Initialize(int year, int day)
        {
            _year = year;
            _day = day;
            _filePath = GetFilePath(year, day);
            WriteNewDayFile(year, day, _filePath).GetAwaiter().GetResult();
        }
    }
}
