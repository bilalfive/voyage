using System;
using UnityEngine;

[ExecuteInEditMode]
public class ExiHouse : MonoBehaviour
{
	private void Start()
	{
		this.TerrainLayerMask.value = 1024;
	}

	private void Update()
	{
		if (this.SetNow)
		{
			this.SetNow = false;
			this.SetOnGround();
			base.transform.up = this.NormalToGround(base.transform.position);
		}
	}

	protected void SetOnGround()
	{
		Ray ray = new Ray(new Vector3(base.transform.position.x, base.transform.position.y + 20f, base.transform.position.z), Vector3.down);
		RaycastHit raycastHit;
		if (Physics.Raycast(ray, out raycastHit, 100f, this.TerrainLayerMask))
		{
			base.transform.position = new Vector3(base.transform.position.x, raycastHit.point.y + 0.02f, base.transform.position.z);
		}
	}

	protected Vector3 GetGround()
	{
		Ray ray = new Ray(new Vector3(base.transform.position.x, base.transform.position.y + 20f, base.transform.position.z), Vector3.down);
		RaycastHit raycastHit;
		Physics.Raycast(ray, out raycastHit, 100f, this.TerrainLayerMask);
		return raycastHit.point;
	}

	protected Vector3 PointOnGround(Vector3 point)
	{
		Ray ray = new Ray(new Vector3(point.x, point.y + 20f, point.z), Vector3.down);
		RaycastHit raycastHit;
		Physics.Raycast(ray, out raycastHit, 100f, this.TerrainLayerMask);
		return raycastHit.point;
	}

	protected Vector3 NormalToGround(Vector3 point)
	{
		Ray ray = new Ray(new Vector3(point.x, point.y + 20f, point.z), Vector3.down);
		RaycastHit raycastHit;
		Physics.Raycast(ray, out raycastHit, 100f, this.TerrainLayerMask);
		return raycastHit.normal;
	}

	protected Vector3 PointOnGround(Vector3 point, float radius)
	{
		Vector3 origin = new Vector3(point.x + UnityEngine.Random.Range(-radius, radius), point.y + 20f, point.z + UnityEngine.Random.Range(-radius, radius));
		Ray ray = new Ray(origin, Vector3.down);
		RaycastHit raycastHit;
		Physics.Raycast(ray, out raycastHit, 100f, this.TerrainLayerMask);
		return raycastHit.point;
	}

	protected LayerMask TerrainLayerMask;

	public bool SetNow;
}
