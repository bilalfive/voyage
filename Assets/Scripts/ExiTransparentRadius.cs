using System;
using UnityEngine;

public class ExiTransparentRadius : MonoBehaviour
{
	private void Start()
	{
		this.tr = base.gameObject.transform;
		this.cam = GameObject.Find("Cam").transform;
		this.c = new Color(1f, 1f, 1f, 1f);
	}

	private void Update()
	{
		this.r = Mathf.Abs(this.cam.position.x - this.tr.position.x) + Mathf.Abs(this.cam.position.z - this.tr.position.z);
		GetComponent<Renderer>().enabled = (this.r < this.visibleRadius);
		if (this.r < this.visibleRadius)
		{
			if (this.r > this.maxRad)
			{
				this.a = 1f;
			}
			if (this.r <= this.maxRad && this.r >= this.minRad)
			{
				this.a = (this.r - this.minRad) / (this.maxRad - this.minRad);
			}
			if (this.r < this.minRad)
			{
				this.a = 0f;
			}
			this.c.a = this.a;
			this.TransparentMaterial.SetColor("_TintColor", this.c);
		}
	}

	public Material TransparentMaterial;

	public float minRad = 10f;

	public float maxRad = 20f;

	public float visibleRadius = 100f;

	private Transform cam;

	private Transform tr;

	private Color c;

	private float r;

	private float a;
}
