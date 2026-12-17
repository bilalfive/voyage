using System;
using UnityEngine;

public class SetRuFirstLaunch : MonoBehaviour
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("first", 0) == 0)
		{
			PlayerPrefs.SetString("Lang", "RU");
			PlayerPrefs.SetInt("first", 1);
		}
	}

	private void Update()
	{
	}
}
