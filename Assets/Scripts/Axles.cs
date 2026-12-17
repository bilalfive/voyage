using System;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Rigidbody))]
public class Axles : MonoBehaviour
{
	private void CheckWheels()
	{
		if (this.frontAxle.leftWheel == null)
		{
			UnityEngine.Debug.LogWarning("UnityCar: front left wheel not assigned  (" + base.transform.name + ")");
		}
		if (this.frontAxle.rightWheel == null)
		{
			UnityEngine.Debug.LogWarning("UnityCar: front right wheel not assigned  (" + base.transform.name + ")");
		}
		if (this.rearAxle.leftWheel == null)
		{
			UnityEngine.Debug.LogWarning("UnityCar: rear left wheel not assigned  (" + base.transform.name + ")");
		}
		if (this.rearAxle.rightWheel == null)
		{
			UnityEngine.Debug.LogWarning("UnityCar: rear right wheel not assigned  (" + base.transform.name + ")");
		}
	}

	private void Start()
	{
		this.CheckWheels();
	}

	private void Awake()
	{
		this.SetWheels();
	}

	public void SetWheels()
	{
		if (this.frontAxle.leftWheel)
		{
			this.frontAxle.leftWheel.wheelPos = WheelPos.FRONT_LEFT;
		}
		if (this.frontAxle.rightWheel)
		{
			this.frontAxle.rightWheel.wheelPos = WheelPos.FRONT_RIGHT;
		}
		if (this.rearAxle.leftWheel)
		{
			this.rearAxle.leftWheel.wheelPos = WheelPos.REAR_LEFT;
		}
		if (this.rearAxle.rightWheel)
		{
			this.rearAxle.rightWheel.wheelPos = WheelPos.REAR_RIGHT;
		}
		this.frontAxle.wheels = new Wheel[0];
		if (this.frontAxle.leftWheel != null && this.frontAxle.rightWheel != null)
		{
			this.frontAxle.wheels = new Wheel[2];
			this.frontAxle.wheels[0] = this.frontAxle.leftWheel;
			this.frontAxle.wheels[1] = this.frontAxle.rightWheel;
		}
		else if (this.frontAxle.leftWheel != null || this.frontAxle.rightWheel != null)
		{
			this.frontAxle.wheels = new Wheel[1];
			if (this.frontAxle.leftWheel != null)
			{
				this.frontAxle.wheels[0] = this.frontAxle.leftWheel;
			}
			else
			{
				this.frontAxle.wheels[0] = this.frontAxle.rightWheel;
			}
		}
		this.frontAxle.camber = Mathf.Clamp(this.frontAxle.camber, -10f, 10f);
		this.rearAxle.wheels = new Wheel[0];
		if (this.rearAxle.leftWheel != null && this.rearAxle.rightWheel != null)
		{
			this.rearAxle.wheels = new Wheel[2];
			this.rearAxle.wheels[0] = this.rearAxle.leftWheel;
			this.rearAxle.wheels[1] = this.rearAxle.rightWheel;
		}
		else if (this.rearAxle.leftWheel != null || this.rearAxle.rightWheel != null)
		{
			this.rearAxle.wheels = new Wheel[1];
			if (this.rearAxle.leftWheel != null)
			{
				this.rearAxle.wheels[0] = this.rearAxle.leftWheel;
			}
			else
			{
				this.rearAxle.wheels[0] = this.rearAxle.rightWheel;
			}
		}
		this.rearAxle.camber = Mathf.Clamp(this.rearAxle.camber, -10f, 10f);
		Wheel[] array = new Wheel[this.otherAxles.Length * 2];
		int num = 0;
		foreach (Axle axle in this.otherAxles)
		{
			if (axle.leftWheel != null && axle.rightWheel != null)
			{
				axle.wheels = new Wheel[2];
				axle.wheels[0] = (array[num] = axle.leftWheel);
				axle.wheels[1] = (array[num + 1] = axle.rightWheel);
				num += 2;
			}
			else
			{
				axle.wheels = new Wheel[1];
				if (axle.leftWheel != null)
				{
					axle.wheels[0] = (array[0] = axle.leftWheel);
				}
				else
				{
					axle.wheels[0] = (array[0] = axle.rightWheel);
				}
				num++;
			}
			axle.camber = Mathf.Clamp(axle.camber, -10f, 10f);
		}
		this.otherWheels = new Wheel[num];
		array.CopyTo(this.otherWheels, 0);
		this.allWheels = new Wheel[this.frontAxle.wheels.Length + this.rearAxle.wheels.Length + this.otherWheels.Length];
		this.frontAxle.wheels.CopyTo(this.allWheels, 0);
		this.rearAxle.wheels.CopyTo(this.allWheels, this.frontAxle.wheels.Length);
		if (this.otherWheels.Length != 0)
		{
			this.otherWheels.CopyTo(this.allWheels, this.frontAxle.wheels.Length + this.rearAxle.wheels.Length);
		}
	}

	[HideInInspector]
	public Wheel[] otherWheels = new Wheel[0];

	[HideInInspector]
	public Wheel[] allWheels;

	public Axle frontAxle = new Axle();

	public Axle rearAxle = new Axle();

	public Axle[] otherAxles = new Axle[0];
}
