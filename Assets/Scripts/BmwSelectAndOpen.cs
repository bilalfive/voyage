using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class BmwSelectAndOpen : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		ObscuredPrefs.SetBool("M5Opened", true);
		ObscuredPrefs.SetInt("SelCar", 9);
		FaderNGUI faderNGUI = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
		faderNGUI.FadeOut("garage");
	}
}
