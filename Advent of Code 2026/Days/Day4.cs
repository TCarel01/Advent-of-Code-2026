using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace Advent_of_Code_2026.Days;

public static class Day4
{

    public static int Day4Part1Solver(string filename)
    {
        List<string> input = AdventOfCode2026Parser.ParseInputAsSingleArrayOfStrings(filename);

        int returnInt = 0;

        foreach (var curBarcode in input)
        {
            int i = 0;
            while (!CheckIfCodeCanBeParsed(curBarcode, ++i)) ;
            returnInt += i;

        }

        return returnInt;
    }

    public static int Day4Part2Solver(string filename)
    {
        List<string> input = AdventOfCode2026Parser.ParseInputAsSingleArrayOfStrings(filename);

        string joinedInput = string.Join("", input);

        int barcodeCount = 0;
        while (!CheckIfCodeCanBeParsed(joinedInput, ++barcodeCount)) ;

        return barcodeCount;
    }

    private static bool CheckIfCodeCanBeParsed(string curBarcode, int curSequenceSize)
    {
        Dictionary<int, char> takenSlots = new();

        for (int i = 0; i < curBarcode.Length; ++i)
        {
            int curIdx = i % curSequenceSize;
            if (curBarcode[i] == '?') continue;

            if (takenSlots.ContainsKey(curIdx) && takenSlots[curIdx] != curBarcode[i])
            {
                return false;
            }
            takenSlots[curIdx] = curBarcode[i];
        }
        return true;
    }
}