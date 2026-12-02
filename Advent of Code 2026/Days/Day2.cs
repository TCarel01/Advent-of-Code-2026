namespace Advent_of_Code_2026.Days;

public static class Day2
{
    public static int Day2Part1Solver(string filename)
    {
        List<char> input =  AdventOfCode2026Parser.ParseInputAsSingleArrayOfStrings(filename).First().ToCharArray().ToList();
        return Traverser(input);
    }
    
    public static int Day2Part2Solver(string filename)
    {
        Dictionary<char, int> bestOrder = new Dictionary<char, int>()
        {
            { 'r', 0 },
            { 'v', 1 },
            { 'b', 2 },
            { 'g', 3 },
            { 'y', 4 },
            { 'o', 5 },
        };
        
        List<char> input =  AdventOfCode2026Parser.ParseInputAsSingleArrayOfStrings(filename).First().ToCharArray().ToList();
        input.Sort((a, b) => bestOrder[a] - bestOrder[b]);
        
        return Traverser(input);
    }

    private static int Traverser(List<char> input)
    {
        Dictionary<char, int> wayPointIdxMap = new Dictionary<char, int>()
        {
            { 'r', 0 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 }
        };
        
        return input.Aggregate(0, (curPosition, instruction) => curPosition % 6 < wayPointIdxMap[instruction] ?
                curPosition + wayPointIdxMap[instruction] - curPosition % 6 :
                curPosition + 6 - curPosition % 6 + wayPointIdxMap[instruction]);
    }
}