using System.Buffers;

namespace AoC;

public static class Puzzle2
{
    public static (long part1, long part2) Solve(IPuzzleInput puzzleInput)
    {
        ReadOnlySpan<char> pattern = "roygbv";

        ReadOnlySpan<char> program = puzzleInput.LoadInput().AsSpan();
        var part1 = CalculateSteps(pattern, program);

        return (part1, 0);
    }

    private static int CalculateSteps(ReadOnlySpan<char> pattern, ReadOnlySpan<char> program)
    {
        var patternLength = pattern.Length;

        var steps = 0;
        var currentChar = 'r';
        foreach (char c in program)
        {
            if (c == currentChar) { steps += patternLength; continue; }
            steps += (pattern.IndexOf(c) - pattern.IndexOf(currentChar) + patternLength) % patternLength;
            currentChar = c;
        }

        return steps;
    }
}
