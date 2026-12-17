using System;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class TOD_LightAtNight : MonoBehaviour
{
	protected void Start()
	{
		this.lightComponent = base.GetComponent<Light>();
		this.lightIntensity = this.lightComponent.intensity;
		this.lightComponent.enabled = TOD_Sky.Instance.IsNight;
	}

	protected void Update()
	{
		int num = (!TOD_Sky.Instance.IsNight) ? -1 : 1;
		this.lerpTime = Mathf.Clamp01(this.lerpTime + (float)num * Time.deltaTime / this.fadeTime);
		this.lightComponent.intensity = Mathf.Lerp(0f, this.lightIntensity, this.lerpTime);
		this.lightComponent.enabled = (this.lightComponent.intensity > 0f);
	}

	public float fadeTime = 1f;

	private float lerpTime;

	private Light lightComponent;

	private float lightIntensity;
}
