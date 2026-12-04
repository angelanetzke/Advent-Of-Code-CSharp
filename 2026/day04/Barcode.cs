namespace Day04;

internal class Barcode(string elements)
{
	private readonly string elements = elements;

	public long GetMinimumInstructions()
	{
		for (int length = 1; length <= elements.Length; length++)
		{
			if (IsValid(length))
			{
				return length;
			}
		}
		return elements.Length;
	}

	private bool IsValid(int length)
	{
		for (int offset = 0; offset < length; offset++)
		{
			HashSet<char> colors = [];
			int segmentStart = 0;
			while (segmentStart + offset < elements.Length)
			{
				if (elements[segmentStart + offset] != '?')
				{
					colors.Add(elements[segmentStart + offset]);
					if (colors.Count > 1)
					{
						return false;
					}
				}
				segmentStart += length;
			}
		}
		return true;
	}
}