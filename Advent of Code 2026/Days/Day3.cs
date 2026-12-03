namespace Advent_of_Code_2026.Days;

public class Day3
{
    public static int Day3Part1Solver(string filename)
    {
        List<List<string>> input = AdventOfCode2026Parser.ParseInputAsArrayOfStrings(filename);

        int totalCount = 0;

        for (int row = 0; row < input.Count; ++row)
        {
            for (int col = 0; col < input[row].Count; ++col)
            {
                if (input[row][col] != "#")
                {
                    continue;
                }
                int expander = 1;
                while (row + expander < input.Count && col + expander < input[row].Count)
                {
                    if (input[row + expander][col] == "#" && input[row][col + expander] == "#" && input[row + expander][col + expander] == "#")
                    {
                        totalCount += 1;
                    }

                    expander += 1;
                }
            }
        }

        return totalCount;
    }
    
    public static int Day3Part2Solver(string filename)
    {
        List<List<string>> input = AdventOfCode2026Parser.ParseInputAsArrayOfStrings(filename);

        int totalCount = 0;


        for (int row = 0; row < input.Count; ++row)
        {
            for (int col = 0; col < input[row].Count; ++col)
            {
                if (input[row][col] != "#")
                {
                    continue;
                }

                int expander = 1;
                for (int colDifference = 1; colDifference <= expander; ++colDifference)
                {
                    for (int rowD)
                }
            }
        }


        return 2;
    }
}