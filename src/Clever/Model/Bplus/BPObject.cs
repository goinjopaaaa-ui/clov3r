using System;
using System.Collections.Generic;

namespace Clever.Model.Bplus;

public class BPObject : IComparable
{
	public string extension;

	public string name;

	public string summary;

	public List<Member> members = new List<Member>();

	public int CompareTo(object obj)
	{
		BPObject bPObject = (BPObject)obj;
		if (extension == bPObject.extension)
		{
			return name.CompareTo(bPObject.name);
		}
		return extension.CompareTo(bPObject.extension);
	}
}
