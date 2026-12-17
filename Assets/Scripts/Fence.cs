using System;
using UnityEngine;

public class Fence : MonoBehaviour
{
	private void OnCollisionEnter(Collision collision)
	{
		this.force = collision.relativeVelocity.magnitude * collision.gameObject.GetComponent<Rigidbody>().mass;
		if (this.force > this.MinImpactForce)
		{
			this.body = base.gameObject.AddComponent<Rigidbody>();
			this.body.mass = this.MassOfFinalObject;
			UnityEngine.Object.Destroy(this);
		}
	}

	public float MinImpactForce = 1f;

	public float MassOfFinalObject = 200f;

	private float force;

	private Rigidbody body;
}
