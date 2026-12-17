using System;
using UnityEngine;
using UnityEngine.Events;

public class ExiWeather : MonoBehaviour
{
	public void Activate()
	{
		this.start_time = Time.timeSinceLevelLoad;
		this.activated = true;
	}

	private void Start()
	{
		this.sky = (TOD_Sky)GameObject.Find("Sky").GetComponent(typeof(TOD_Sky));
		this.hw = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		this.sky.Clouds.Coverage = 0f;
	}

	private void Update()
	{
		if (this.activated)
		{
			if (Time.timeSinceLevelLoad - this.start_time > this.weather_time - 20f)
			{
				this.weather_lerp = (Time.timeSinceLevelLoad - this.start_time - (this.weather_time - 20f)) / 20f;
				this.rain.transform.position = this.hw.car.transform.position + Vector3.up * 5f;
				if (this.weather_lerp > 1f)
				{
					this.weather_lerp = 1f;
				}
			}
			else
			{
				this.weather_lerp = 0f;
			}
			if (this.trigger_action != null && !this.triggered && Time.timeSinceLevelLoad - this.start_time > this.trigger_time)
			{
				this.triggered = true;
				this.trigger_action.Invoke();
			}
			this.sky.Atmosphere.Fogginess = this.weather_lerp;
			RenderSettings.fogDensity = this.weather_lerp / 20f;
			this.sky.Clouds.Coverage = this.weather_lerp;
		}
	}

	public GameObject rain;

	public float weather_time;

	private float start_time;

	private TOD_Sky sky;

	public float weather_lerp;

	private Highway hw;

	public UnityEvent trigger_action;

	public float trigger_time;

	private bool triggered;

	private bool activated;
}
