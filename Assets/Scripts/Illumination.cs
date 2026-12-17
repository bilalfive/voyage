using System;
using UnityEngine;

public class Illumination : MonoBehaviour
{
	private void Start()
	{
		this.hw = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		this.nightPrepared = !this.hw.isNight;
		this.cc_max = 200 + UnityEngine.Random.Range(0, 200);
		TOD_Sky tod_Sky = (TOD_Sky)GameObject.Find("Sky Dome").gameObject.GetComponent(typeof(TOD_Sky));
		bool flag = tod_Sky.Cycle.Hour < 8f || tod_Sky.Cycle.Hour > 18f;
		if (flag)
		{
			GetComponent<Renderer>().material.SetFloat("_EmissionLM", this.NightValue);
		}
		if (!flag)
		{
			GetComponent<Renderer>().material.SetFloat("_EmissionLM", 0f);
		}
		this.nightPrepared = flag;
	}

	private void Update()
	{
		this.cc++;
		if (this.cc > this.cc_max)
		{
			this.CheckLight();
			this.cc = 0;
		}
	}

	private void CheckLight()
	{
		if (this.hw.isNight != this.nightPrepared)
		{
			if (this.hw.isNight)
			{
				GetComponent<Renderer>().material.SetFloat("_EmissionLM", this.NightValue);
			}
			if (!this.hw.isNight)
			{
				GetComponent<Renderer>().material.SetFloat("_EmissionLM", 0f);
			}
			this.nightPrepared = this.hw.isNight;
		}
	}

	private Highway hw;

	private bool nightPrepared;

	private int cc;

	private int cc_max;

	public float NightValue = 2f;
}
