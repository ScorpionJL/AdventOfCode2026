namespace AoC;

public static class Puzzle1
{
    public static (long part1, long part2) Solve(IPuzzleInput puzzleInput)
    {
        var part1 = puzzleInput.ReadInput()
            .CountBy(val => val)
            .OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => int.Parse(kvp.Key))
            .Product();

        var part2 = puzzleInput.ReadInput()
            .CountBy(val => val)
            .OrderBy(kvp => kvp.Value)
            .Take(3)
            .Select(common => int.Parse(common.Key))
            .Product();

        return (part1, part2);
    }
}
