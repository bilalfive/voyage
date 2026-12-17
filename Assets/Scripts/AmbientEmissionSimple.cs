using System;
using UnityEngine;

[ExecuteInEditMode]
public class AmbientEmissionSimple : MonoBehaviour
{
	private void Start()
	{
		this.l = GameObject.Find("Light").GetComponent<Light>();
	}

	private void Update()
	{
		this.ComputeColor();
		foreach (Material material in this.mats)
		{
			material.SetColor("_Emission", this.c);
		}
	}

	private void ComputeColor()
	{
		this.c = new Color((this.l.color.r + 1.2f * RenderSettings.ambientLight.r) * 0.2f, (this.l.color.g + 1.2f * RenderSettings.ambientLight.g) * 0.2f, (this.l.color.b + 1.2f * RenderSettings.ambientLight.b) * 0.2f);
	}

	public Material[] mats;

	private Light l;

	public Color c;
}
