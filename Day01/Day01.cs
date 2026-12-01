namespace AdventOfCode2026.Day01;

public class Day01
{
    const string inputPath = @"Day01/Input.txt";

    internal static void Task1and2() 
    {
        List<int> ids = [.. File.ReadAllLines(inputPath).Select(int.Parse)];

        List<Container> topMostIds = [.. ids
            .GroupBy(i => i)
            .Select(g => new Container(g.Key, g.Count()))
            .OrderByDescending(i => i.Count)];

        Console.WriteLine($"Task 1: {topMostIds.Take(3).Select(i => i.Id).Aggregate(1, (a, b) => a * b)}");
        Console.WriteLine($"Task 2: {topMostIds.TakeLast(3).Select(i => i.Id).Aggregate(1, (a, b) => a * b)}");
    }

    private record Container(int Id, int Count);
}