using System.Collections.Generic;

namespace Clever.Model.Bplus;

public class LineStack
{
	public List<int> backwards = new List<int>();

	public List<int> forwards = new List<int>();

	public bool bActive;

	public int MaxItems { get; set; } = 100;

	public void PushBackwards(int iLine)
	{
		if (!bActive && (backwards.Count <= 0 || iLine != backwards[backwards.Count - 1]))
		{
			backwards.Add(iLine);
			while (backwards.Count > MaxItems)
			{
				backwards.RemoveAt(0);
			}
		}
	}

	public void PushForwards(int iLine)
	{
		if (forwards.Count <= 0 || iLine != forwards[0])
		{
			forwards.Insert(0, iLine);
			while (forwards.Count > MaxItems)
			{
				forwards.RemoveAt(forwards.Count - 1);
			}
		}
	}

	public int GetBackwards()
	{
		if (backwards.Count < 2)
		{
			return -1;
		}
		PushForwards(backwards[backwards.Count - 1]);
		backwards.RemoveAt(backwards.Count - 1);
		return backwards[backwards.Count - 1];
	}

	public int GetForwards()
	{
		if (forwards.Count == 0)
		{
			return -1;
		}
		int result = forwards[0];
		forwards.RemoveAt(0);
		return result;
	}
}
