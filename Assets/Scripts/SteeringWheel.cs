using System;
using UnityEngine;

public class SteeringWheel : MonoBehaviour
{
	private void Start()
	{
		this.myTransform = base.transform;
		if (this.rotateAroundY)
		{
			this.v = this.myTransform.localEulerAngles.y;
		}
		else
		{
			this.v = this.myTransform.localEulerAngles.z;
		}
	}

	private void Update()
	{
		if (this.carController)
		{
			if (this.rotateAroundY)
			{
				this.v = this.myTransform.localEulerAngles.y;
				this.myTransform.localEulerAngles = new Vector3(this.myTransform.localEulerAngles.x, Mathf.Lerp(this.v, this.carController.steering * this.maxSteeringAngle, 0.2f), this.myTransform.localEulerAngles.z);
			}
			else
			{
				this.v = Mathf.Lerp(this.v, this.carController.steering * this.maxSteeringAngle, Time.deltaTime);
				this.myTransform.localEulerAngles = new Vector3(this.myTransform.localEulerAngles.x, this.myTransform.localEulerAngles.y, this.v);
			}
			this.current_steering_angle = this.v;
		}
	}

	public float maxSteeringAngle = 270f;

	public bool rotateAroundY;

	private Transform myTransform;

	public CarController carController;

	private float v;

	public float current_steering_angle;
}
