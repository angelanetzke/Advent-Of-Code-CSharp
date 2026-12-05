using Day05;
using System.Diagnostics;

Console.WriteLine("Advent of Code 2026, Day 5");
string[] allLines = File.ReadAllLines("input.txt");
Part1(allLines);
Part2(allLines);

static void Part1(string[] allLines)
{
	Stopwatch timer = new();
	timer.Start();
	MicroWave m = new(allLines[0]);
	long result = m.GetThreeButtonResults();
	timer.Stop();
	Console.WriteLine($"Part 1: {result} ({timer.ElapsedMilliseconds} ms)");
}

static void Part2(string[] allLines)
{
	Stopwatch timer = new();
	timer.Start();
	MicroWave m = new(allLines[0]);
	long result = m.GetMaxButtonResults();
	timer.Stop();
	Console.WriteLine($"Part 2: {result} ({timer.ElapsedMilliseconds} ms)");
}
