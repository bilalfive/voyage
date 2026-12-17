using System;
using UnityEngine;

[ExecuteInEditMode]
public class TerrainSquare : MonoBehaviour
{
	private void Awake()
	{
		this.my_transform = base.gameObject.transform;
		if (Application.isPlaying)
		{
			this.cam_transform = Camera.main.gameObject.transform;
		}
	}

	private void Update()
	{
		if (Application.isPlaying)
		{
			this.radius = Mathf.Abs(this.cam_transform.position.x - this.my_transform.position.x) + Mathf.Abs(this.cam_transform.position.y - this.my_transform.position.y) + Mathf.Abs(this.cam_transform.position.z - this.my_transform.position.z);
			if (this.hasTerrain)
			{
				if (this.radius > this.VisibleRange)
				{
					this.DestroyTerrain();
				}
			}
			else if (this.radius < this.VisibleRange)
			{
				this.CreateTerrain();
			}
		}
		else
		{
			if (this.GenerateNow)
			{
				this.GenerateNow = false;
				this.CreateTerrain();
			}
			if (this.DestroyNow)
			{
				this.DestroyNow = false;
				this.DestroyTerrain();
			}
		}
	}

	private void CreateTerrain()
	{
		this.terrain = (UnityEngine.Object.Instantiate(Resources.Load("Road/" + this.PrefabName), this.my_transform.position, this.my_transform.rotation) as GameObject);
		this.hasTerrain = true;
	}

	private void DestroyTerrain()
	{
		UnityEngine.Object.DestroyImmediate(this.terrain);
		this.hasTerrain = false;
	}

	public string PrefabName;

	public float VisibleRange = 400f;

	public bool GenerateNow;

	public bool DestroyNow;

	[HideInInspector]
	private float radius;

	private Transform cam_transform;

	private Transform my_transform;

	private bool hasTerrain;

	private GameObject terrain;
}
