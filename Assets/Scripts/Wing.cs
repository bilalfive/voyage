using System;
using UnityEngine;

public class Wing : MonoBehaviour
{
	private void Start()
	{
		Transform transform = base.transform;
		this.myTransform = base.transform;
		while (transform != null && transform.GetComponent<Rigidbody>() == null)
		{
			transform = transform.parent;
		}
		if (transform != null)
		{
			this.body = transform.GetComponent<Rigidbody>();
		}
		transform = base.transform;
		while (transform.GetComponent<CarDynamics>() == null)
		{
			transform = transform.parent;
		}
		this.cardynamics = transform.GetComponent<CarDynamics>();
	}

	private void FixedUpdate()
	{
		if (this.body != null)
		{
			float num = this.body.velocity.x * this.body.velocity.x + this.body.velocity.z * this.body.velocity.z;
			if (num > 0.1f)
			{
				this.downForce = 0.5f * this.area * (float)this.angleOfAttack * this.dragCoefficient * this.cardynamics.airDensity * num;
				this.dragForce = 0.5f * this.dragCoefficient * this.area * this.cardynamics.airDensity * num;
				this.body.AddForceAtPosition(-this.downForce * this.myTransform.up, this.myTransform.position);
				this.body.AddForceAtPosition(-this.dragForce * this.myTransform.forward, this.myTransform.position);
				UnityEngine.Debug.DrawRay(this.myTransform.position, -this.downForce * this.myTransform.up / 1000f, Color.white);
				UnityEngine.Debug.DrawRay(this.myTransform.position, -this.dragForce * this.myTransform.forward / 1000f, Color.white);
			}
		}
	}

	public float dragCoefficient = 0.05f;

	public int angleOfAttack = 1;

	public float area = 1f;

	public float downForce;

	public float dragForce;

	private Rigidbody body;

	private Transform myTransform;

	private CarDynamics cardynamics;
}
