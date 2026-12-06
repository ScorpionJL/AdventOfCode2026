using AoC;

List<PuzzleAction> puzzles =
[
    SolveDay1,
    SolveDay2,
];

var day = int.TryParse(args.FirstOrDefault(), out var d) ? d : puzzles.Count;
if (day < 1 || day > puzzles.Count)
{
    Console.WriteLine($"Invalid day.  Must be between 1 and {puzzles.Count}");
    return;
}

puzzles[day - 1]();


static void SolveDay1(bool sample = false)
{
    IPuzzleInput input = PuzzleInput.Create(1, sample);
    var (part1, part2) = Puzzle1.Solve(input);
    Console.WriteLine($"""
    Part 1:  {part1}
    Part 2:  {part2}
    """);
}

static void SolveDay2(bool sample = false)
{
    IPuzzleInput input = PuzzleInput.Create(2, sample);
    var (part1, part2) = Puzzle2.Solve(input);
    Console.WriteLine($"""
    Part 1:  {part1}
    Part 2:  {part2}
    """);
}

delegate void PuzzleAction(bool sample = false);
