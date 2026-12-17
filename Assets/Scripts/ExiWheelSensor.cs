using System;
using UnityEngine;

public class ExiWheelSensor : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SetWheel(GameObject car)
	{
		Drivetrain drivetrain = (Drivetrain)car.GetComponent(typeof(Drivetrain));
		if (drivetrain.transmission == Drivetrain.Transmissions.FWD && (this.WheelName == "WheelRL" || this.WheelName == "WheelRR"))
		{
			base.gameObject.SetActive(false);
			return;
		}
		if (drivetrain.transmission == Drivetrain.Transmissions.RWD && (this.WheelName == "WheelFL" || this.WheelName == "WheelFR"))
		{
			base.gameObject.SetActive(false);
			return;
		}
		Transform transform = GameObject.Find(this.WheelName).transform;
		Wheel wheel = (Wheel)transform.GetComponent(typeof(Wheel));
		wheel.onDyno = true;
		if (transform.localPosition.x < 0f)
		{
			Vector3 position = new Vector3(transform.position.x - 0.8f, 0.326f, transform.position.z);
			base.transform.position = position;
		}
		if (transform.localPosition.x > 0f)
		{
			Vector3 position2 = new Vector3(transform.position.x + 0.8f, 0.326f, transform.position.z);
			base.transform.position = position2;
		}
		foreach (object obj in transform)
		{
			Transform transform2 = (Transform)obj;
			transform2.gameObject.SetActive(false);
		}
		this.support.parent = transform;
		this.support.localPosition = Vector3.zero;
	}

	public string WheelName;

	public Transform support;
}
