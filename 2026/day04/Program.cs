using Day04;
using System.Diagnostics;

Console.WriteLine("Advent of Code 2026, Day 4");
string[] allLines = File.ReadAllLines("input.txt");
Part1(allLines);
Part2(allLines);

static void Part1(string[] allLines)
{
	Stopwatch timer = new();
	timer.Start();
	long result = 0;
	foreach (string l in allLines)
	{
		Barcode b = new (l);
		result +=  b.GetMinimumInstructions();
	}
	timer.Stop();
	Console.WriteLine($"Part 1: {result} ({timer.ElapsedMilliseconds} ms)");
}

static void Part2(string[] allLines)
{
	Stopwatch timer = new();
	timer.Start();
	Barcode b = new (string.Join("", allLines));
	long result = b.GetMinimumInstructions();
	timer.Stop();
	Console.WriteLine($"Part 2: {result} ({timer.ElapsedMilliseconds} ms)");
}
