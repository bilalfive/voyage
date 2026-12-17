using System;
using UnityEngine;

public class BtnLoadGarage : MonoBehaviour
{
	private void OnClick()
	{
		FaderNGUI faderNGUI = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
		faderNGUI.FadeOut("garage");
	}
}
