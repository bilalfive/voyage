using System;
/*using AppodealAds.Unity.Api;*/
using UnityEngine;

public class ExiAppoDeal : MonoBehaviour
{
	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(this);
	//	Appodeal.initialize("ccf3768338cf226e1b8735bf53089f3c6551877b4a0f5294", 131);
	}

	public void ShowSkippable()
	{
	//	Appodeal.show(3);
	}

	public void ShowNonSkippable()
	{
	//	Appodeal.show(128);
	}
}
