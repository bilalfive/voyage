using System;
using UnityEngine;

public abstract class Modifier : MonoBehaviour
{
	private void Start()
	{
		this.body = GetComponent<Rigidbody>();
		this.carDynamics = base.GetComponent<CarDynamics>();
		this.axles = base.GetComponent<Axles>();
		if (this.overallStrength < 0f)
		{
			this.overallStrength = 0f;
		}
		if (this.COGHelperStrength < 0f)
		{
			this.COGHelperStrength = 0f;
		}
		if (this.torqueHelperStrength < 0f)
		{
			this.torqueHelperStrength = 0f;
		}
		if (this.gripHelperStrength < 0f)
		{
			this.gripHelperStrength = 0f;
		}
	}

	private void OnDisable()
	{
		this.ResetParameters();
	}

	protected abstract void COGHelper(out float COGYShift, float absLateralSlip, float overallStrength);

	protected abstract void TorqueHelper(out float torque, float absLateralSlip, float lateralSlip, float overallStrength);

	protected abstract void GripHelper(out float gripSlip, out float gripVelo, float absLateralSlip, float overallStrength);

	protected abstract void ResetParameters();

	private void FixedUpdate()
	{
		this.overallStrength = Mathf.Clamp01(this.overallStrength);
		this.veloKmh = Mathf.Abs(this.carDynamics.velo * 3.6f);
		if (this.veloKmh > this.minVelocity)
		{
			this.lateralSlip = this.MaxLateralSlip();
			this.absLateralSlip = Mathf.Abs(this.lateralSlip);
			this.COGHelper(out this.COGYShift, this.absLateralSlip, this.overallStrength);
			this.TorqueHelper(out this.torque, this.absLateralSlip, this.lateralSlip, this.overallStrength);
			this.GripHelper(out this.gripSlip, out this.gripVelo, this.absLateralSlip, this.overallStrength);
		}
		else
		{
			this.ResetParameters();
		}
	}

	protected void SetCOGYPosition(float COGYShift)
	{
		if (this.carDynamics.centerOfMass != null)
		{
			this.carDynamics.centerOfMass.localPosition = new Vector3(this.carDynamics.xlocalPosition, this.carDynamics.ylocalPosition - COGYShift, this.carDynamics.zlocalPosition);
			this.body.centerOfMass = this.carDynamics.centerOfMass.localPosition;
		}
	}

	private float MaxLateralSlip()
	{
		float num = 0f;
		foreach (Wheel wheel in this.axles.allWheels)
		{
			float num2 = Mathf.Abs(wheel.lateralSlip);
			if (num < num2)
			{
				num = wheel.lateralSlip;
			}
		}
		return num;
	}

	public float minVelocity = 35f;

	public float overallStrength = 0.5f;

	public float COGHelperStrength = 1f;

	public float torqueHelperStrength = 1f;

	public float gripHelperStrength = 1f;

	protected CarDynamics carDynamics;

	protected Axles axles;

	protected float COGYShift;

	protected float torque;

	protected float gripSlip;

	protected float gripVelo;

	protected Rigidbody body;

	protected float lateralSlip;

	protected float absLateralSlip;

	protected float veloKmh;
}
