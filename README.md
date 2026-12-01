# Advent.of.Code

Advent of Code is an Advent calendar of small programming puzzles for a variety of skill sets and skill levels that can be solved in any programming language you like.

https://adventofcode.com

## Setup

1. Install the .NET 8 SDK.
2. Copy `Advent.of.Code/appsettings.example.json` to `Advent.of.Code/appsettings.json` and paste in your adventofcode.com session cookie. `appsettings.json` is git-ignored.

## Running a day

```
cd Advent.of.Code
dotnet run -- 2024 8
```

With no arguments, today's puzzle runs during December 1-25. The puzzle input is downloaded to `{year}/{day}/input.txt` on first run; inputs are git-ignored.

## Adding a day

1. Copy `Advent.of.Code/TemplateDay.cs` to `Advent.of.Code/{year}/{day}/Day{day}.cs`.
2. Replace `_YYYY`, `TemplateDay`, `{year}` and `{day}`, and fill in the title and difficulty.
3. Return the answer from `Part1` and `Part2`. `Day.Run` prints and times them; return `null` for a part that is not solved yet.

## Years

- [2015](./Advent.of.Code/2015/README.md)
- [2022](./Advent.of.Code/2022/README.md)
- [2023](./Advent.of.Code/2023/README.md)
- [2024](./Advent.of.Code/2024/README.md)
