using System;
using UnityEngine;

public class UpgradeWheels : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public Transform[] upgWheels;

	public float forwardGripFactor;

	public float sidewaysGripFactor;

	public float radius;

	public float rim_radius;

	public float wheel_width;

	public float wheel_mass;

	public CarDynamics.Tires tiresFront;

	public CarDynamics.Tires tiresRear;
}
