using System.Diagnostics;

Console.WriteLine("Advent of Code 2026, Day 2");
string[] allLines = File.ReadAllLines("input.txt");
string input = allLines[0];
Dictionary<(char, char), int> distances = new ()
{
	{ ('r', 'r'), 6 }, { ('r', 'o'), 1 }, { ('r', 'y'), 2 }, { ('r', 'g'), 3 }, { ('r', 'b'), 4 }, { ('r', 'v'), 5 },
	{ ('o', 'r'), 5 }, { ('o', 'o'), 6 }, { ('o', 'y'), 1 }, { ('o', 'g'), 2 }, { ('o', 'b'), 3 }, { ('o', 'v'), 4 },
	{ ('y', 'r'), 4 }, { ('y', 'o'), 5 }, { ('y', 'y'), 6 }, { ('y', 'g'), 1 }, { ('y', 'b'), 2 }, { ('y', 'v'), 3 },
	{ ('g', 'r'), 3 }, { ('g', 'o'), 4 }, { ('g', 'y'), 5 }, { ('g', 'g'), 6 }, { ('g', 'b'), 1 }, { ('g', 'v'), 2 },
	{ ('b', 'r'), 2 }, { ('b', 'o'), 3 }, { ('b', 'y'), 4 }, { ('b', 'g'), 5 }, { ('b', 'b'), 6 }, { ('b', 'v'), 1 },
	{ ('v', 'r'), 1 }, { ('v', 'o'), 2 }, { ('v', 'y'), 3 }, { ('v', 'g'), 4 }, { ('v', 'b'), 5 }, { ('v', 'v'), 6 }
};
Part1(input, distances);
Part2(input, distances);

static void Part1(string input, Dictionary<(char, char), int> distances)
{
	Stopwatch timer = new();
	timer.Start();	
	long result = 0;
	char current = 'r';
	foreach (char c in input)
	{
		result += distances[(current, c)];
		current = c;	
	}		
	timer.Stop();
	Console.WriteLine($"Part 1: {result} ({timer.ElapsedMilliseconds} ms)");
}

static void Part2(string input, Dictionary<(char, char), int> distances)
{
	Stopwatch timer = new();
	timer.Start();
	long result = 0;
	List<char> remaining = [..input.ToCharArray()];
	char current = 'r';
	while (remaining.Count > 0)
	{
		int nextIndex = GetIndexOfFarthest(current, remaining, distances);
		result += distances[(current, remaining[nextIndex])];
		current = remaining[nextIndex];
		remaining.RemoveAt(nextIndex);		
	}
	timer.Stop();
	Console.WriteLine($"Part 2: {result} ({timer.ElapsedMilliseconds} ms)");
}

static int GetIndexOfFarthest(char current, List<char> remaining, Dictionary<(char, char), int> distances)
{
	if (remaining.Count == 1)
	{
		return 0;
	}
	int longestDistance = -1;
	int longestIndex = -1;
	for (int i = 0; i < remaining.Count; i++)
	{
		int d = distances[(current, remaining[i])];
		if (d > longestDistance)
		{
			longestDistance = d;
			longestIndex = i;
		}
	}
	return longestIndex;
}
