using System;
using System.Collections.Generic;
using UnityEngine;

public class WMG_Caching_Functions : IWMG_Caching_Functions
{
	public void updateCacheAndFlagFloat(ref float cache, float val, ref bool flag)
	{
		if (cache != val)
		{
			cache = val;
			flag = true;
		}
	}

	public void updateCacheAndFlagInt(ref int cache, int val, ref bool flag)
	{
		if (cache != val)
		{
			cache = val;
			flag = true;
		}
	}

	public void updateCacheAndFlagString(ref string cache, string val, ref bool flag)
	{
		if (cache != val)
		{
			cache = val;
			flag = true;
		}
	}

	public void updateCacheAndFlagColor(ref Color cache, Color val, ref bool flag)
	{
		if (cache != val)
		{
			cache = val;
			flag = true;
		}
	}

	public void updateCacheAndFlagBool(ref bool cache, bool val, ref bool flag)
	{
		if (cache != val)
		{
			cache = val;
			flag = true;
		}
	}

	public void updateCacheAndFlagObject(ref UnityEngine.Object cache, UnityEngine.Object val, ref bool flag)
	{
		if (cache != val)
		{
			cache = val;
			flag = true;
		}
	}

	public void updateCacheAndFlagStringList(ref List<string> cache, List<string> val, ref bool flag)
	{
		if (cache.Count != val.Count)
		{
			cache = new List<string>(val);
			flag = true;
		}
		else
		{
			for (int i = 0; i < val.Count; i++)
			{
				if (val[i] != cache[i])
				{
					cache = new List<string>(val);
					flag = true;
					break;
				}
			}
		}
	}

	public void SwapFloats(ref float val1, ref float val2)
	{
		float num = val1;
		val1 = val2;
		val2 = num;
	}

	public void SwapInts(ref int val1, ref int val2)
	{
		int num = val1;
		val1 = val2;
		val2 = num;
	}

	public void SwapBools(ref bool val1, ref bool val2)
	{
		bool flag = val1;
		val1 = val2;
		val2 = flag;
	}
}
