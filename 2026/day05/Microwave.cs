namespace Day05;
using System.Text.RegularExpressions;

internal class MicroWave
{
	private enum ButtonFunction { VALUE, MULITPLY, DIVIDE, REPLACE, OCTAL, BACKSPACE };
	private readonly List<(ButtonFunction, int[])> buttons = [];
	private static readonly Regex numberRegex = new(@"\d+");

	public MicroWave(string input)
	{
		string[] tokens = input.Split(' ');
		foreach (string t in tokens)
		{
			MatchCollection mc = numberRegex.Matches(t);
			if (mc.Count == 2)
			{
				int first = int.Parse(mc[0].Value);
				int second = int.Parse(mc[1].Value);
				buttons.Add((ButtonFunction.REPLACE, [first, second]));
			}
			else if (mc.Count == 1)
			{
				if (t[1] == '*')
				{
					int value = int.Parse(mc[0].Value);
					buttons.Add((ButtonFunction.MULITPLY, [value]));
				}
				else if (t[1] == '/')
				{
					int value = int.Parse(mc[0].Value);
					buttons.Add((ButtonFunction.DIVIDE, [value]));
				}
				else
				{
					int value = int.Parse(mc[0].Value);
					buttons.Add((ButtonFunction.VALUE, [value]));
				}
			}
			else if (mc.Count == 0)
			{
				if (t == "[oct]")
				{
					buttons.Add((ButtonFunction.OCTAL, []));
				}
				else if (t == "[bksp]")
				{
					buttons.Add((ButtonFunction.BACKSPACE, []));
				}
			}
		}
	}

	public long GetThreeButtonResults()
	{
		HashSet<long> result = [];
		Queue<(long, int)> queue = [];
		queue.Enqueue((0, 0));
		while (queue.Count > 0)
		{
			(long, int) current = queue.Dequeue();
			result.Add(current.Item1);
			if (current.Item2 == 3)
			{
				continue;
			}
			foreach ((ButtonFunction, int[]) b in buttons)
			{
				long next = PressButton(current.Item1, b);
				if (result.Contains(next))
				{
					continue;
				}
				else
				{
					queue.Enqueue((next, current.Item2 + 1));
				}
			}
		}
		return result.Sum();
	}

	public long GetMaxButtonResults()
	{
		HashSet<long> result = [];
		Queue<long> queue = [];
		queue.Enqueue(0L);
		while (queue.Count > 0)
		{
			long current = queue.Dequeue();
			result.Add(current);
			foreach ((ButtonFunction, int[]) b in buttons)
			{
				long next = PressButton(current, b);
				if (result.Contains(next) || next > 9999)
				{
					continue;
				}
				else
				{
					queue.Enqueue(next);
				}
			}
		}
		return result.Sum();
	}

	private static long PressButton(long startValue, (ButtonFunction, int[]) button)
	{
		string s;
		switch (button.Item1)
		{
			case ButtonFunction.VALUE:
				return startValue == 0 ? button.Item2[0] : startValue * 10 + button.Item2[0];
			case ButtonFunction.MULITPLY:
				return startValue * button.Item2[0];
			case ButtonFunction.DIVIDE:
				return startValue / button.Item2[0];
			case ButtonFunction.REPLACE:
				s = startValue.ToString();
				s = s.Replace((char)('0' + button.Item2[0]), (char)('0' + button.Item2[1]));
				return long.Parse(s);
			case ButtonFunction.OCTAL:
				s = Convert.ToString(startValue, 8);
				return long.Parse(s);
			case ButtonFunction.BACKSPACE:
				return startValue == 0 ? 0L : startValue / 10;
		}
		return -1L;
	}
}