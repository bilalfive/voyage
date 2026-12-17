using System;
using UnityEngine;

public class ExitDynoClick : MonoBehaviour
{
	private void OnClick()
	{
		if (!string.IsNullOrEmpty(this.levelName))
		{
			Dynamometer dynamometer = (Dynamometer)GameObject.Find("Dynamometer").GetComponent(typeof(Dynamometer));
			dynamometer.RestoreTexture();
			FaderNGUI faderNGUI = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
			faderNGUI.FadeOut(this.levelName);
		}
	}

	public string levelName;
}
