using System;
using UnityEngine;

public class ExiIntake : MonoBehaviour
{
	private void Awake()
	{
		this.dt = (Drivetrain)base.gameObject.transform.root.GetComponent(typeof(Drivetrain));
		this.pos = base.gameObject.transform;
		this.was = GameObject.FindGameObjectsWithTag("water");
		if (this.was.Length == 0)
		{
			base.enabled = false;
		}
	}

	private void Update()
	{
		this.cc++;
		if (this.cc >= this.was.Length)
		{
			this.cc = 0;
			this.dt.in_water = this.was_in_water;
			this.was_in_water = false;
		}
		if (this.PointInOABB(this.pos.position, (BoxCollider)this.was[this.cc].GetComponent<Collider>()))
		{
			this.was_in_water = true;
		}
	}

	private bool PointInOABB(Vector3 point, BoxCollider box)
	{
		point = box.transform.InverseTransformPoint(point) - box.center;
		float num = box.size.x * 0.5f;
		float num2 = box.size.y * 0.5f;
		float num3 = box.size.z * 0.5f;
		return point.x < num && point.x > -num && point.y < num2 && point.y > -num2 && point.z < num3 && point.z > -num3;
	}

	private Drivetrain dt;

	private int cc;

	private Transform pos;

	private bool was_in_water;

	private GameObject[] was;
}
