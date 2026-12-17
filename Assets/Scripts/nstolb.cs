using System;
using UnityEngine;

public class nstolb : MonoBehaviour
{
	private void Start()
	{
		this.hw = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		this.nightPrepared = !this.hw.isNight;
		this.cc_max = 200 + UnityEngine.Random.Range(0, 200);
		TOD_Sky tod_Sky = (TOD_Sky)GameObject.Find("Sky Dome").gameObject.GetComponent(typeof(TOD_Sky));
		bool active = tod_Sky.Cycle.Hour < 8f || tod_Sky.Cycle.Hour > 18f;
		for (int i = 0; i < this.lights.Length; i++)
		{
			this.lights[i].gameObject.SetActive(active);
		}
		this.nightPrepared = active;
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
			for (int i = 0; i < this.lights.Length; i++)
			{
				this.lights[i].gameObject.SetActive(this.hw.isNight);
			}
			this.nightPrepared = this.hw.isNight;
		}
	}

	private Highway hw;

	private bool nightPrepared;

	public Transform[] lights;

	private int cc;

	private int cc_max;
}
