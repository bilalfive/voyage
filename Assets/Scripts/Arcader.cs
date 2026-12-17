using System;
using UnityEngine;

public class Arcader : Modifier
{
	protected override void COGHelper(out float COGYShift, float absLateralSlip, float strength)
	{
		COGYShift = Mathf.Clamp01(absLateralSlip) * 0.35f * strength * this.COGHelperStrength;
		base.SetCOGYPosition(COGYShift);
	}

	protected override void TorqueHelper(out float torque, float absLateralSlip, float lateralSlip, float strength)
	{
		torque = (absLateralSlip - 1f) * Mathf.Sign(lateralSlip) * 10000f * strength * this.torqueHelperStrength;
		if (absLateralSlip > 1f)
		{
			this.body.AddRelativeTorque(-Vector3.up * torque);
		}
	}

	protected override void GripHelper(out float gripSlip, out float gripVelo, float absLateralSlip, float strength)
	{
		gripSlip = (gripVelo = 0f);
		foreach (Wheel wheel in this.axles.allWheels)
		{
			gripSlip = Mathf.Clamp01(absLateralSlip) * strength;
			wheel.gripSlip = gripSlip;
			gripVelo = (this.veloKmh - this.minVelocity) * 0.0015f * strength * this.gripHelperStrength;
			wheel.gripVelo = gripVelo;
		}
	}

	protected override void ResetParameters()
	{
		if (this.carDynamics != null)
		{
			this.COGHelper(out this.COGYShift, 0f, 0f);
		}
		if (this.axles.allWheels != null)
		{
			this.GripHelper(out this.gripSlip, out this.gripVelo, 0f, 0f);
		}
	}
}
