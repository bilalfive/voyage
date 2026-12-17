using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class ExiTeleporter : MonoBehaviour
{
	private void Awake()
	{
		this.FactoryMode = ObscuredPrefs.GetBool("FactoryMode", false);
	}

	private void OnTriggerEnter()
	{
		if (!this.FactoryMode)
		{
			TOD_Sky tod_Sky = (TOD_Sky)GameObject.Find("Sky").GetComponent(typeof(TOD_Sky));
			ObscuredPrefs.SetFloat("Hour", tod_Sky.Cycle.Hour);
			ObscuredPrefs.SetString("PlayerPoint", this.GotoPoint);
			ObscuredPrefs.SetBool(this.GotoPoint, true);
			FaderNGUI faderNGUI = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
			faderNGUI.FadeOut("map");
		}
	}

	public string GotoPoint;

	private bool FactoryMode;
}
