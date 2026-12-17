using System;
using UnityEngine;

[ExecuteInEditMode]
public class AmbientEmission : MonoBehaviour
{
	private void Start()
	{
		this.l = GameObject.Find("Light").GetComponent<Light>();
		this.hw = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		this.use_sky = GameObject.Find("Sky");
		if (this.use_sky)
		{
			this.sky = (TOD_Sky)GameObject.Find("Sky").GetComponent(typeof(TOD_Sky));
		}
	}

	private void Update()
	{
		this.ComputeColor();
		foreach (Material material in this.mats)
		{
			material.SetColor("_Emission", this.c);
		}
		this.CheckNight();
	}

	private void ComputeColor()
	{
		if (this.use_sky && this.sky.Atmosphere.Fogginess > 0.01f)
		{
			this.c = (this.l.color * (1f - this.sky.Atmosphere.Fogginess) + 0.1f * RenderSettings.fogColor * this.sky.Atmosphere.Fogginess * 0.1f + 1.2f * RenderSettings.ambientLight) * (0.2f + this.sky.Atmosphere.Fogginess * 0.1f);
		}
		else
		{
			this.c = new Color((this.l.color.r + 1.2f * RenderSettings.ambientLight.r) * 0.2f, (this.l.color.g + 1.2f * RenderSettings.ambientLight.g) * 0.2f, (this.l.color.b + 1.2f * RenderSettings.ambientLight.b) * 0.2f);
		}
	}

	private void CheckNight()
	{
		if (this.hw.isNight)
		{
			if (!this.SetNight)
			{
				this.TurnLight(true);
			}
		}
		else if (this.SetNight)
		{
			this.TurnLight(false);
		}
	}

	private void TurnLight(bool isOn)
	{
		this.SetNight = isOn;
		if (isOn)
		{
		}
	}

	public Material[] mats;

	private Light l;

	public Color c;

	private bool SetNight = true;

	private Highway hw;

	private TOD_Sky sky;

	private bool use_sky;
}
