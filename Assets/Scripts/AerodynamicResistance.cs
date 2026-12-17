using System;
using UnityEngine;

public class AerodynamicResistance : MonoBehaviour
{
	private void Start()
	{
		this.body = GetComponent<Rigidbody>();
		this.cardynamics = base.GetComponent<CarDynamics>();
	}

	private void FixedUpdate()
	{
		if (this.body.velocity.sqrMagnitude <= 0.001f)
		{
			this.dragForce = 0f;
		}
		else
		{
			this.dragForce = 0.5f * this.Cx * this.Area * this.cardynamics.airDensity * this.body.velocity.sqrMagnitude;
		}
		this.body.AddForce(-this.dragForce * this.body.velocity.normalized);
	}

	public float Cx = 0.3f;

	public float Area = 1.858f;

	public float dragForce;

	private Rigidbody body;

	private CarDynamics cardynamics;
}
