using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class BtnTime : MonoBehaviour
{
	private void OnClick()
	{
		ObscuredPrefs.SetFloat("Hour", this.time);
		this.lang = PlayerPrefs.GetString("Lang", "EN");
		this.EnPanel.SetActive(this.lang == "EN");
		this.RuPanel.SetActive(this.lang == "RU");
		this.TimePanel.SetActive(false);
	}

	public float time;

	public GameObject EnPanel;

	public GameObject RuPanel;

	public GameObject TimePanel;

	private string lang;
}
