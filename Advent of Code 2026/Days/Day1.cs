namespace Advent_of_Code_2026.Days;

public static class Day1
{

    public static int Day1Part1Solver(string filename)
    {
        return Solver(filename, true);
    }

    public static int Day1Part2Solver(string filename)
    {
        return Solver(filename, false);
    }

    private static int Solver(string filename, bool isMaxHeap)
    {
        List<int> input = AdventOfCode2026Parser.ParseInputAsInts(filename).Select(e => e.First()).ToList();
        Dictionary<int, int> frequencyDict = new Dictionary<int, int>();
        PriorityQueue<int, int> frequencyQueue = new PriorityQueue<int, int>();


        SetUpDict(frequencyDict, input);
        EnqueueDict(frequencyDict, frequencyQueue, isMaxHeap);

        int finalProduct = frequencyQueue.Count >= 3
            ? frequencyQueue.Dequeue() * frequencyQueue.Dequeue() * frequencyQueue.Dequeue()
            : -1;
        return finalProduct;
    }

    private static void EnqueueDict(Dictionary<int, int> dict, PriorityQueue<int, int> queue, bool isMaxHeap)
    {
        int maxHeapConstant = isMaxHeap ? -1 : 1;
        
        foreach (var key in dict.Keys)
        {
            queue.Enqueue(key, maxHeapConstant * dict[key]);
        }
    }

    private static void SetUpDict(Dictionary<int, int> dict, List<int> input)
    {
        foreach (var curInt in input)
        {
            if (!dict.ContainsKey(curInt))
            {
                dict[curInt] = 0;
            }
            ++dict[curInt];
        }
    }
}