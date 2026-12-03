namespace Day03;

internal class Forest
{
	private readonly HashSet<(int, int)> trees = [];

	public Forest(string[] allLines)
	{
		for (int r = 0; r < allLines.Length; r++)
		{
			for (int c = 0; c < allLines[r].Length; c++)
			{
				if (allLines[r][c] == '#')
				{
					trees.Add((r, c));
				}
			}
		}
	}

	public long GetSquareCount()
	{
		long count = 0L;
		foreach ((int, int) t in trees)
		{
			count += GetSquareCountForTree(t);
		}
		return count;
	}

	public long GetSquareCount2()
	{
		long count = 0L;
		foreach ((int, int) t in trees)
		{
			count += GetSquareCountForTree2(t);
		}
		return count;
	}

	private long GetSquareCountForTree((int, int) upperLeft)
	{
		long count = 0L;
		List<(int, int)> others 
			= [..trees.Where(x => x.Item1 > upperLeft.Item1 && x.Item1 - upperLeft.Item1 == x.Item2 - upperLeft.Item2)];
		foreach ((int, int) o in others)
		{
			count += trees.Contains((upperLeft.Item1, o.Item2)) && trees.Contains((o.Item1, upperLeft.Item2)) ? 1L : 0L;
		}
		return count;
	}

	private long GetSquareCountForTree2((int, int) upperLeft)
	{
		long count = 0L;
		List<(int, int)> others = [..trees.Where(x => x.Item1 >= upperLeft.Item1 && x.Item2 > upperLeft.Item2)];
		foreach ((int, int) o in others)
		{
			int delta1 = o.Item1 - upperLeft.Item1;
			int delta2 = o.Item2 - upperLeft.Item2;
			count += trees.Contains((upperLeft.Item1 + delta2, upperLeft.Item2 - delta1)) 
				&& trees.Contains((o.Item1 + delta2, o.Item2 - delta1))? 1L : 0L;
		}
		return count;
	}
}