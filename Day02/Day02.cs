namespace AdventOfCode2026.Day02;

public class Day02
{
    const string inputPath = @"Day02/Input.txt";

    internal static void Task1and2() 
    {
        string program = File.ReadLines(inputPath).First();
        char[] waypoints = ['r', 'o',  'y', 'g', 'b', 'v'];
        int steps = 0;
        int idx = 0;

        for (int i = 0; i < program.Length; i++)
        {
            char c = program[i];
            do
            {
                idx = (((idx+1)%waypoints.Length) + waypoints.Length) % waypoints.Length;
                steps++;
            } while(waypoints[idx] != c);
        }

        Console.WriteLine($"Task 1: {steps}");

        steps = 0;
        idx = 0;
        int[] waypointCounter = new int[6];

        for (int i = 0; i < 6; i++)
            waypointCounter[i] = program.Count(c => c == waypoints[i]);

        while(waypointCounter.Any(c => c != 0))
        {
            if (waypointCounter[idx] != 0) 
            {
                steps += 6;
                waypointCounter[idx]--;
            }
            else
            {
                for(int i = 5; i >= 0; i--)
                {
                    int newIdx = (((idx + i) % waypointCounter.Length) + waypointCounter.Length) % waypointCounter.Length;
                    if (waypointCounter[newIdx] != 0)
                    {
                        steps += i;
                        waypointCounter[newIdx]--;
                        idx = newIdx;
                        break;
                    }
                }
             }
        }

        Console.WriteLine($"Task 2: {steps}");
    }
}