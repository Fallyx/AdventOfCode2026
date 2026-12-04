using System.Numerics;

namespace AdventOfCode2026.Day03;

public class Day03
{
    const string inputPath = @"Day03/Input.txt";

    internal static void Task1and2()
    {
        List<string> lines = [.. File.ReadAllLines(inputPath)];
        float maxX = lines[0].Length - 1;
        float maxY = lines.Count - 1;

        List<Vector2> trees = [];

        for(int y = lines.Count - 1; y >= 0; y--)
        {
            for (int x = lines[0].Length - 1; x >= 0; x--)
            {
                    if (lines[y][x] == '#')
                    {
                         trees.Add(new Vector2(x, y));
                    }
            }
        }

        int countSquaresT1 = 0;
        int countSquaresT2 = 0;

        for (int i = trees.Count - 1; i >= 3; i--)
        {
            Vector2 currentTree = trees[i];
            trees.RemoveAt(i);

            foreach(Vector2 tree2 in trees)
            {
                float dx = tree2.X - currentTree.X;
                float dy = tree2.Y - currentTree.Y;

                if (dx < 0 || dy < 0 )
                    continue;

                Vector2 tree3 = new(tree2.X - dy, tree2.Y + dx);
                Vector2 tree4 = new(tree3.X - dx, tree3.Y - dy);
            
                countSquaresT1+=CountSquares(tree2, dx, dy, trees);
                countSquaresT2+=CountSquaresRotated(currentTree, tree2, dx, dy, trees);
            }
        }

        Console.WriteLine($"Task 1: {countSquaresT1}");
        Console.WriteLine($"Task 2: {countSquaresT2}");
    }

    static int CountSquares(Vector2 tree2, float dx, float dy, List<Vector2> trees)
    {
        if (Math.Abs(dx) != Math.Abs(dy))
            return 0;

        Vector2 tree3 = new(tree2.X, tree2.Y - dy);
        Vector2 tree4 = new(tree2.X - dx, tree2.Y);

        if (trees.Any(v => v == tree3) && trees.Any(v => v == tree4))
            return 1;

        return 0;
    }

    static int CountSquaresRotated(Vector2 tree1, Vector2 tree2, float dx, float dy, List<Vector2> trees)
    {
        if (dx < 0 || dy < 0 )
            return 0;

        Vector2 tree3 = new(tree2.X - dy, tree2.Y + dx);
        Vector2 tree4 = new(tree3.X - dx, tree3.Y - dy);

        if (trees.Any(v => v == tree3) && trees.Any(v => v == tree4))
            return 1;

        return 0;
    }
}