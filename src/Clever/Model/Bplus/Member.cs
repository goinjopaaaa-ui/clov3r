using System;
using System.Collections.Generic;
using System.Reflection;

namespace Clever.Model.Bplus;

public class Member : IComparable
{
	public string name;

	public MemberTypes type;

	public string summary;

	public Dictionary<string, string> arguments = new Dictionary<string, string>();

	public string returns;

	public Dictionary<string, string> other = new Dictionary<string, string>();

	public int CompareTo(object obj)
	{
		Member member = (Member)obj;
		if (type == member.type)
		{
			return name.CompareTo(member.name);
		}
		return -type.CompareTo(member.type);
	}
}
