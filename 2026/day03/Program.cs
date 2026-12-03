using Day03;
using System.Diagnostics;

Console.WriteLine("Advent of Code 2026, Day 3");
string[] allLines = File.ReadAllLines("input.txt");
Part1(allLines);
Part2(allLines);

static void Part1(string[] allLines)
{
	Stopwatch timer = new();
	timer.Start();
	Forest f = new (allLines);
	long result = f.GetSquareCount();
	timer.Stop();
	Console.WriteLine($"Part 1: {result} ({timer.ElapsedMilliseconds} ms)");
}

static void Part2(string[] allLines)
{
	Stopwatch timer = new();
	timer.Start();
	Forest f = new (allLines);
	long result = f.GetSquareCount2();
	timer.Stop();
	Console.WriteLine($"Part 2: {result} ({timer.ElapsedMilliseconds} ms)");
}
