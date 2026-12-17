using System;
using UnityEngine;

public class NightIlluminator : MonoBehaviour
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
					material.SetFloat("_EmissionLM", 1.3f);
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

	private Highway hw;

	private bool isNight;
}
