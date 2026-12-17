using System;
using System.Collections.Generic;
using UnityEngine;

public interface IWMG_Caching_Functions
{
	void updateCacheAndFlagFloat(ref float cache, float val, ref bool flag);

	void updateCacheAndFlagInt(ref int cache, int val, ref bool flag);

	void updateCacheAndFlagString(ref string cache, string val, ref bool flag);

	void updateCacheAndFlagColor(ref Color cache, Color val, ref bool flag);

	void updateCacheAndFlagBool(ref bool cache, bool val, ref bool flag);

	void updateCacheAndFlagObject(ref UnityEngine.Object cache, UnityEngine.Object val, ref bool flag);

	void updateCacheAndFlagStringList(ref List<string> cache, List<string> val, ref bool flag);

	void SwapFloats(ref float val1, ref float val2);

	void SwapInts(ref int val1, ref int val2);

	void SwapBools(ref bool val1, ref bool val2);
}
