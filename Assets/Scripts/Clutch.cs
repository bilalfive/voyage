using System;
using UnityEngine;

public class Clutch
{
	public float GetDragImpulse(float engine_speed, float drive_speed, float engineInertia, float totalRotationalInertia, float ratio, float wheelImpulse, float engineTorqueImpulse)
	{
		float num = totalRotationalInertia / (ratio * ratio);
		this.impulseLimit = this.clutch_position * this.maxTorque * Time.deltaTime;
		this.speedDiff = engine_speed - drive_speed;
		float num2 = engineInertia * num * this.speedDiff;
		float num3 = engineInertia * (wheelImpulse / ratio);
		float num4 = num * engineTorqueImpulse;
		float value = (num2 - num3 + num4) / (engineInertia + num);
		return Mathf.Clamp(value, -this.impulseLimit, this.impulseLimit);
	}

	public void SetClutchPosition(float value)
	{
		this.clutch_position = value;
	}

	public float GetClutchPosition()
	{
		return this.clutch_position;
	}

	public float maxTorque;

	public float speedDiff;

	private float clutch_position;

	private float impulseLimit;
}
