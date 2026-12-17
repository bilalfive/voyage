using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class TimeClick : MonoBehaviour
{
	private void Start()
	{
		this.lb = (UILabel)base.gameObject.GetComponent(typeof(UILabel));
		this.sky = (TOD_Sky)GameObject.Find("Sky").GetComponent(typeof(TOD_Sky));
		this.sky.Cycle.Hour = ObscuredPrefs.GetFloat("Hour", 9f);
	}

	private void Update()
	{
		this.lb.text = Mathf.FloorToInt(this.sky.Cycle.Hour).ToString("00") + ":" + Mathf.Round(60f * (this.sky.Cycle.Hour - Mathf.Floor(this.sky.Cycle.Hour))).ToString("00");
	}

	private void OnClick()
	{
		ObscuredPrefs.SetFloat("Hour", this.sky.Cycle.Hour);
		this.sky.Cycle.Hour += 1f;
		if ((double)this.sky.Cycle.Hour > 23.99)
		{
			this.sky.Cycle.Hour = 0f;
		}
		garage garage = (garage)GameObject.Find("garage").GetComponent(typeof(garage));
		garage.UpdateCarLightFromTime();
	}

	private UILabel lb;

	private TOD_Sky sky;
}
