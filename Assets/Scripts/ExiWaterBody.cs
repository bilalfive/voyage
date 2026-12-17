using System;
using UnityEngine;

public class ExiWaterBody : MonoBehaviour
{
	private void Awake()
	{
		this.dt = (Drivetrain)base.gameObject.transform.root.GetComponent(typeof(Drivetrain));
		this.pos = base.gameObject.transform;
		this.was = GameObject.FindGameObjectsWithTag("water");
		this.wd = new WaterDescription[this.was.Length];
		int num = 0;
		foreach (GameObject gameObject in this.was)
		{
			this.wd[num] = (WaterDescription)gameObject.GetComponent(typeof(WaterDescription));
			num++;
		}
		if (this.wd.Length == 0)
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
			this.SwitchWater(this.was_in_water);
			this.was_in_water = false;
		}
		if (this.PointInOABB(this.pos.position, (BoxCollider)this.was[this.cc].GetComponent<Collider>()))
		{
			this.was_in_water = true;
			this.dragForce = this.wd[this.cc].dragForce * Mathf.Clamp(this.wd[this.cc].gameObject.GetComponent<Collider>().bounds.max.y - this.pos.position.y, 0f, 1f);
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

	private void SwitchWater(bool InWater)
	{
		if (this.BodyInWater != InWater)
		{
			if (InWater)
			{
				this.rb.drag = this.dragForce;
				this.rb.angularDrag = this.dragForce;
			}
			else
			{
				this.rb.drag = 0f;
				this.rb.angularDrag = 0f;
			}
			this.BodyInWater = InWater;
		}
	}

	private bool BodyInWater;

	private Drivetrain dt;

	private int cc;

	private Transform pos;

	private bool was_in_water;

	private GameObject[] was;

	public Rigidbody rb;

	private float dragForce;

	private WaterDescription[] wd;
}
