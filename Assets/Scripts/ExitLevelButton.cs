using System;
using UnityEngine;

public class ExitLevelButton : MonoBehaviour
{
	private void OnClick()
	{
		string scene = "garage";
		if (GameObject.Find("highway") && GameObject.Find("highway").GetComponent<Highway>().FactoryMode)
		{
			scene = "factory";
		}
		FaderNGUI faderNGUI = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
		faderNGUI.FadeOut(scene);
	}
}
