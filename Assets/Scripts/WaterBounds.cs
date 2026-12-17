using System;
using UnityEngine;

public class WaterBounds : MonoBehaviour
{
	public void Setup(Vector3 Center, Vector3 Size)
	{
		this.center = Center;
		this.size = Size;
	}

	public bool Contain(Vector3 Point)
	{
		return Point.x > this.center.x - this.size.x / 2f && Point.x < this.center.x + this.size.x / 2f && Point.y > this.center.y - this.size.y / 2f && Point.y < this.center.y + this.size.y / 2f && Point.z > this.center.z - this.size.z / 2f && Point.z < this.center.z + this.size.z / 2f;
	}

	public bool CanRestoreCar;

	public Vector3 center;

	public Vector3 size;
}
