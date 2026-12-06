using System.Collections.Frozen;
using System.Text;

namespace AoC;

public static class Puzzle2
{
    private const string PATTERN = "roygbv";
    
    public static (long part1, long part2) Solve(IPuzzleInput puzzleInput)
    {

        string program = puzzleInput.LoadInput();
        var part1 = CalculateSteps(PATTERN, program);
        var part2 = Rearrange(program);
        return (part1, part2);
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

    private static long Rearrange(string program)
    {
        FrozenDictionary<char, int> charCounts = program
            .CountBy(ch => ch)
            .ToFrozenDictionary();

        var sb = new StringBuilder(program.Length);
        sb.Append('r', charCounts.GetValueOrDefault('r'));
        sb.Append('v', charCounts.GetValueOrDefault('v'));
        sb.Append('b', charCounts.GetValueOrDefault('b'));
        sb.Append('g', charCounts.GetValueOrDefault('g'));
        sb.Append('y', charCounts.GetValueOrDefault('y'));
        sb.Append('o', charCounts.GetValueOrDefault('o'));
        Console.WriteLine($"{program} - {sb}");

        return CalculateSteps(PATTERN, sb.ToString());
    }
}
