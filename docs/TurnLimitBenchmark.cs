using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Assets.PathfindingAlgorithm;
using UnityEngine;

internal static class TurnLimitBenchmark
{
    private static readonly string[] MapRows =
    {
        "...................",
        "...................",
        ".....##..##..##....",
        ".....##..##..##....",
        ".....##..##..##....",
        ".........##........",
        ".........##........",
        ".S...##..##..##..G.",
        ".....##......##....",
        ".....##......##....",
        ".....##..##..##....",
        ".....##..##..##....",
        ".....##..##..##....",
        "...................",
        "..................."
    };

    private const int WarmupSearches = 30;
    private const int BatchCount = 21;
    private const int SearchesPerBatch = 50;

    public static void Main()
    {
        var graph = BuildMap(out int start, out int goal);
        var finder = new Pathfinder<int>();
        var path = new List<int>();
        int[] limits = { 2, 6 };
        var times = new[] { new double[BatchCount], new double[BatchCount] };

        void Search(int limit)
        {
            if (!finder.TryFindPath(graph, start, goal, path, maxCorners: limit))
                throw new InvalidOperationException("The example requires a path under both limits.");
        }

        for (int i = 0; i < WarmupSearches; i++)
            foreach (int limit in limits)
                Search(limit);

        var timer = new Stopwatch();
        for (int batch = 0; batch < BatchCount; batch++)
        {
            for (int slot = 0; slot < limits.Length; slot++)
            {
                // Alternate which limit runs first in each pair of batches.
                int index = (batch + slot) % limits.Length;
                int limit = limits[index];
                timer.Restart();
                for (int search = 0; search < SearchesPerBatch; search++)
                    Search(limit);
                timer.Stop();
                times[index][batch] = timer.Elapsed.TotalMilliseconds / SearchesPerBatch;
            }
        }

        Console.WriteLine("maxTurns\tlength\tturns\tmedianMs\tvertexIds");
        for (int i = 0; i < limits.Length; i++)
        {
            Search(limits[i]);
            Array.Sort(times[i]);
            double median = times[i][BatchCount / 2];
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture,
                "{0}\t{1:F6}\t{2}\t{3:F6}\t{4}", limits[i], graph.CalcPathLength(path),
                CountTurns(graph, path), median, string.Join(" ", path)));
        }
    }

    private static Graph BuildMap(out int start, out int goal)
    {
        var graph = new Graph();
        int width = MapRows[0].Length;
        graph.Create(width, MapRows.Length);
        start = goal = -1;
        for (int row = 0; row < MapRows.Length; row++)
        {
            for (int x = 0; x < width; x++)
            {
                // The first printed row is the top of the Unity grid.
                var cell = new Vector2Int(x, MapRows.Length - 1 - row);
                switch (MapRows[row][x])
                {
                    case '#': graph.SetImpassable(cell); break;
                    case 'S': start = graph.GetVertex(cell); break;
                    case 'G': goal = graph.GetVertex(cell); break;
                }
            }
        }
        if (start < 0 || goal < 0)
            throw new InvalidOperationException("Missing start or goal.");
        return graph;
    }

    private static int CountTurns(Graph graph, List<int> path)
    {
        int turns = 0, lastMove = 0;
        for (int i = 1; i < path.Count; i++)
        {
            if (graph.HasCorner(path[i], path[i - 1], lastMove))
                turns++;
            lastMove = graph.CalcLastmove(path[i], path[i - 1]);
        }
        return turns;
    }
}
