using System.Reflection;
using Clever.Model.Intellisense;

namespace Clever.Model.Bplus;

public class BPInterop
{
	public BPInterop()
	{
		SetBPObjects();
		SetMethods();
	}

	private void SetBPObjects()
	{
		new BpObjects();
		foreach (IntellisenseObject intellisenseObject in App.IntellisenseObjects)
		{
			if (intellisenseObject.Class.Type == IntellisenseType.Keyword)
			{
				foreach (IntellisenseKeywords keyword in intellisenseObject.Keywords)
				{
					Member member = new Member();
					member.name = keyword.Name;
					member.type = MemberTypes.Custom;
					foreach (string item in keyword.Summary)
					{
						member.summary += item;
						member.summary += " ";
					}
					member.other.Add("example", keyword.Example);
					BpObjects.keywords.Add(member);
				}
				continue;
			}
			BPObject bPObject = new BPObject();
			BpObjects.objects.Add(bPObject);
			bPObject.extension = "SmallBasicEV3Extension";
			bPObject.name = intellisenseObject.Class.Name;
			foreach (string item2 in intellisenseObject.Class.Summary)
			{
				bPObject.summary += item2;
				bPObject.summary += " ";
			}
			foreach (IntellisenseMethod method in intellisenseObject.Methods)
			{
				Member member2 = new Member();
				bPObject.members.Add(member2);
				member2.name = method.Name;
				member2.type = MemberTypes.Method;
				foreach (string item3 in method.Summary)
				{
					member2.summary += item3;
					member2.summary += " ";
				}
				member2.returns = method.Return;
				int num = 0;
				foreach (string item4 in method.ParamName)
				{
					member2.arguments.Add(item4, method.ParamSummary[num]);
					num++;
				}
				if (method.Example != "")
				{
					member2.other.Add("example", method.Example);
				}
			}
			foreach (IntellisenseProperty item5 in intellisenseObject.Property)
			{
				Member member3 = new Member();
				bPObject.members.Add(member3);
				member3.name = item5.Name;
				member3.type = MemberTypes.Method;
				foreach (string item6 in item5.Summary)
				{
					member3.summary += item6;
					member3.summary += " ";
				}
				member3.returns = item5.Return;
				int num2 = 0;
				foreach (string item7 in item5.ParamName)
				{
					member3.arguments.Add(item7, item5.ParamSummary[num2]);
					num2++;
				}
				if (item5.Example != "")
				{
					member3.other.Add("example", item5.Example);
				}
			}
			foreach (IntellisenseEvents item8 in intellisenseObject.Event)
			{
				Member member4 = new Member();
				bPObject.members.Add(member4);
				member4.name = item8.Name;
				member4.type = MemberTypes.Method;
				foreach (string item9 in item8.Summary)
				{
					member4.summary += item9;
					member4.summary += " ";
				}
				member4.returns = item8.Return;
				int num3 = 0;
				foreach (string item10 in item8.ParamName)
				{
					member4.arguments.Add(item10, item8.ParamSummary[num3]);
					num3++;
				}
				if (item8.Example != "")
				{
					member4.other.Add("example", item8.Example);
				}
			}
		}
	}

	private void SetMethods()
	{
		BpObjects.methods.Add("assert");
		BpObjects.methods.Add("buttons");
		BpObjects.methods.Add("byte");
		BpObjects.methods.Add("ev3");
		BpObjects.methods.Add("ev3file");
		BpObjects.methods.Add("f");
		BpObjects.methods.Add("lcd");
		BpObjects.methods.Add("mailbox");
		BpObjects.methods.Add("math");
		BpObjects.methods.Add("motor");
		BpObjects.methods.Add("motorA");
		BpObjects.methods.Add("motorAB");
		BpObjects.methods.Add("motorAC");
		BpObjects.methods.Add("motorAD");
		BpObjects.methods.Add("motorB");
		BpObjects.methods.Add("motorBC");
		BpObjects.methods.Add("motorBD");
		BpObjects.methods.Add("motorC");
		BpObjects.methods.Add("motorCD");
		BpObjects.methods.Add("motorD");
		BpObjects.methods.Add("program");
		BpObjects.methods.Add("row");
		BpObjects.methods.Add("sensor");
		BpObjects.methods.Add("sensor1");
		BpObjects.methods.Add("sensor2");
		BpObjects.methods.Add("sensor3");
		BpObjects.methods.Add("sensor4");
		BpObjects.methods.Add("speaker");
		BpObjects.methods.Add("text");
		BpObjects.methods.Add("thread");
		BpObjects.methods.Add("time");
		BpObjects.methods.Add("vector");
	}
}
