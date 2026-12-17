using System;
using UnityEngine;

public class CarShadow : MonoBehaviour
{
	public void Start()
	{
		this.tr = base.transform;
	}

	public void Awake()
	{
		this.layerMask = (1 << base.transform.parent.gameObject.layer | 1 << base.transform.gameObject.layer | 134217728);
		this.layerMask = ~this.layerMask;
		this.lead = base.transform.parent;
		this.localPos = base.transform.localPosition;
	}

	public void Update()
	{
		Vector3 up = this.NormalToGround(this.tr.position);
		this.tr.position = this.PointOnGroundDy(this.lead.position, 0.03f);
		this.tr.up = up;
		this.tr.RotateAround(this.tr.up, this.lead.rotation.eulerAngles.y / 57.2958f);
	}

	protected Vector3 PointOnGroundDy(Vector3 point, float dy)
	{
		Ray ray = new Ray(new Vector3(point.x, point.y + 0.5f, point.z), Vector3.down);
		RaycastHit raycastHit;
		Physics.Raycast(ray, out raycastHit, 100f, this.layerMask);
		return raycastHit.point + Vector3.up * dy;
	}

	protected Vector3 NormalToGround(Vector3 point)
	{
		Ray ray = new Ray(new Vector3(point.x, point.y + 20f, point.z), Vector3.down);
		RaycastHit raycastHit;
		if (Physics.Raycast(ray, out raycastHit, 100f, this.layerMask))
		{
			return raycastHit.normal;
		}
		return this.lead.position + this.localPos;
	}

	private Transform lead;

	private int layerMask;

	private Vector3 localPos;

	private Transform tr;
}
