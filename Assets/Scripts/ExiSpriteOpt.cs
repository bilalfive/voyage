using System;
using UnityEngine;

[ExecuteInEditMode]
public class ExiSpriteOpt : MonoBehaviour
{
	private void Awake()
	{
		if (!this.cam_transform)
		{
			this.cam_transform = Camera.main.gameObject.transform;
		}
		this.myTransform = base.transform;
		if (!this.cam_transform)
		{
			this.far = 250f;
		}
	}

	private void Update()
	{
		if (this.visible)
		{
			this.myTransform.LookAt(new Vector3(this.cam_transform.position.x, this.myTransform.position.y, this.cam_transform.position.z), Vector3.up);
			if (Mathf.Abs(this.cam_transform.position.x - this.myTransform.position.x) + Mathf.Abs(this.cam_transform.position.z - this.myTransform.position.z) > this.far)
			{
				this.SetInvisible();
			}
		}
		else if (Mathf.Abs(this.cam_transform.position.x - this.myTransform.position.x) + Mathf.Abs(this.cam_transform.position.z - this.myTransform.position.z) < this.far)
		{
			this.SetVisible();
		}
	}

	private void SetInvisible()
	{
		GetComponent<Renderer>().enabled = false;
		this.visible = false;
	}

	private void SetVisible()
	{
		GetComponent<Renderer>().enabled = true;
		this.visible = true;
	}

	private Transform cam_transform;

	private Transform myTransform;

	public float far = 250f;

	private bool visible = true;
}
