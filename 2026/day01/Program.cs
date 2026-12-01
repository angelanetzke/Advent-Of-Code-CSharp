using System.Diagnostics;

Console.WriteLine("Advent of Code 2026, Day 1");
string[] allLines = File.ReadAllLines("input.txt");
List<int> sorted;
Part1(allLines, out sorted);
Part2(allLines, sorted);

static void Part1(string[] allLines, out List<int> sorted)
{
	Stopwatch timer = new();
	timer.Start();
	List<int> idNumbers = [..allLines.Select(int.Parse)];
	Dictionary<int, int> counts = [];
	foreach (int i in idNumbers)
	{
		if (counts.TryGetValue(i, out int oldCount))
		{
			counts[i] = oldCount + 1;
		}
		else
		{
			counts[i] = 1;
		}
	}
	sorted = [..counts.OrderBy(x => x.Value).Select(x => x.Key)];
	long result = sorted[^1] * sorted[^2] * sorted[^3];
	timer.Stop();
	Console.WriteLine($"Part 1: {result} ({timer.ElapsedMilliseconds} ms)");
}

static void Part2(string[] allLines, List<int> sorted)
{
	Stopwatch timer = new();
	timer.Start();	
	long result = sorted[0] * sorted[1] * sorted[2];	
	timer.Stop();
	Console.WriteLine($"Part 2: {result} ({timer.ElapsedMilliseconds} ms)");
}
