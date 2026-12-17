using System;
using UnityEngine;

public class LevelPoints : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public string LevelNameFromPoint(string PointName)
	{
		string result = "Pt1";
		if (PointName == "Pt1")
		{
			result = "way1";
		}
		if (PointName == "Pt2")
		{
			result = "way1";
		}
		return result;
	}
}
