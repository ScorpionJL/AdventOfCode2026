using AoC;

SolveDay1();

static void SolveDay1(bool sample = false)
{
    IPuzzleInput input = PuzzleInput.Create(1, sample);
    var (part1, part2) = Puzzle1.Solve(input);
    Console.WriteLine($"""
    Part 1:  {part1}
    Part 2:  {part2}
    """);
}
