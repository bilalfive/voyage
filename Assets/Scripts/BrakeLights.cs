using System;
using UnityEngine;

public class BrakeLights : MonoBehaviour
{
	private void Awake()
	{
		this.carController = base.transform.GetComponent<CarController>();
		if (this.brakeLights)
		{
			this.startValue = this.brakeLights.GetFloat("_Intensity");
		}
	}

	private void FixedUpdate()
	{
		if (this.brakeLights)
		{
			if (this.carController.brakeKey)
			{
				if (this.intensityValue < this.startValue + 1f)
				{
					this.intensityValue += Time.deltaTime / 0.1f;
					this.brakeLights.SetFloat("_Intensity", this.intensityValue);
				}
			}
			else if (this.intensityValue > this.startValue)
			{
				this.intensityValue -= Time.deltaTime / 0.1f;
				this.brakeLights.SetFloat("_Intensity", this.intensityValue);
			}
		}
	}

	[HideInInspector]
	public CarController carController;

	public Material brakeLights;

	private float startValue;

	private float intensityValue;
}
