using System.Runtime.CompilerServices;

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

        HashSet<string> allUniquePoints = new();

        List<List<(int, int)>> allPoints = new();

        List<(int, int)> allHashPoints = GetAllHashCoords(input);

        List<(int, int)> curCoords = new();

        for (int coord1Idx = 0;  coord1Idx < allHashPoints.Count; ++coord1Idx)
        {
            for (int coord2Idx = coord1Idx + 1;  coord2Idx < allHashPoints.Count; ++coord2Idx)
            {
                (int, int) coord1 = Math.Min(allHashPoints[coord1Idx].Item2, allHashPoints[coord2Idx].Item2) == allHashPoints[coord1Idx].Item2 ? 
                    allHashPoints[coord1Idx] : allHashPoints[coord2Idx];
                (int, int) coord2 = Math.Min(allHashPoints[coord1Idx].Item2, allHashPoints[coord2Idx].Item2) == allHashPoints[coord1Idx].Item2 ?
                    allHashPoints[coord2Idx] : allHashPoints[coord1Idx];

                if (coord1.Item2 == coord2.Item2) continue;

                int xDistance = coord2.Item2 - coord1.Item2;
                int yDistance = coord2.Item1 - coord1.Item1;

                (int, int) coord3 = (coord1.Item1 + xDistance, coord1.Item2 - yDistance);
                (int, int) coord4 = (coord2.Item1 + xDistance, coord2.Item2 - yDistance);

                if (CheckIfPointIsWithinInputAndHasHash(input, coord3) && CheckIfPointIsWithinInputAndHasHash(input, coord4))
                {
                    List<(int, int)> curPoints = [coord1, coord2, coord3, coord4];
                    curPoints.Sort();
                    allUniquePoints.Add(string.Join(",", curPoints));
                }
            }
        }

        return allUniquePoints.Count();
    }

    private static List<(int, int)> GetAllHashCoords(List<List<string>> input)
    {
        List<(int, int)> returnList = new();

        for (int row = 0; row < input.Count; ++row)
        {
            for (int col = 0; col < input[row].Count; ++col)
            {
                if (input[row][col] == "#")
                {
                    returnList.Add((row, col));
                }
            }
        }

        return returnList;
    }

    private static bool CheckIfPointIsWithinInputAndHasHash(List<List<string>> input, (int, int) point)
    {
        return point.Item1 >= 0 && point.Item1 < input.Count && point.Item2 >= 0 && point.Item2 < input[0].Count && input[point.Item1][point.Item2] == "#";
    }
}