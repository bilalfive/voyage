using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class ExiVegetable : MonoBehaviour
{
	private void Awake()
	{
		this.SetInvisible();
		if (!this.cam_transform)
		{
			this.cam_transform = Camera.main.gameObject.transform;
			this.far = (float)ObscuredPrefs.GetInt("trees", 250);
		}
		this.myTransform = base.transform;
		if (Mathf.Abs(this.cam_transform.position.x - this.myTransform.position.x) + Mathf.Abs(this.cam_transform.position.z - this.myTransform.position.z) > this.far)
		{
			this.SetInvisible();
		}
		else
		{
			this.SetVisible();
		}
		this.cc_action = UnityEngine.Random.Range(3, 8);
	}

	private void Update()
	{
		this.cc++;
		if (this.cc == this.cc_action)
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
			this.cc = 0;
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

	public void AlignToGround()
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(base.transform.position + Vector3.up * 25f, -45f * base.transform.up, out raycastHit, 45f, this.layerMask))
		{
			base.transform.position = raycastHit.point;
		}
	}

	private Transform cam_transform;

	private Transform myTransform;

	private int layerMask;

	private float far;

	private bool visible = true;

	private int cc;

	private int cc_action;
}
