using System;
using UnityEngine;

public class NightIlluminatorCustom : MonoBehaviour
{
	private void Start()
	{
		this.hw = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		this.isNight = false;
		this.CheckNight();
		this.isNight = true;
		this.CheckNight();
	}

	private void Update()
	{
		this.CheckNight();
	}

	private void CheckNight()
	{
		if (this.isNight != this.hw.isNight)
		{
			if (this.hw.isNight)
			{
				foreach (Material material in this.materials)
				{
					material.SetFloat("_EmissionLM", this.emission);
				}
			}
			else
			{
				foreach (Material material2 in this.materials)
				{
					material2.SetFloat("_EmissionLM", 0f);
				}
			}
			this.isNight = this.hw.isNight;
		}
	}

	public Material[] materials;

	public float emission = 1f;

	private Highway hw;

	private bool isNight;
}
