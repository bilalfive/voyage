using System;
using UnityEngine;

public class ExiPlane : MonoBehaviour
{
	public void Validate()
	{
		if (!this.valid)
		{
			this.mt = base.gameObject.transform;
			this.mt.position = this.from.position;
			this.mt.forward = this.to.position - base.transform.position;
			UnityEngine.Debug.Log("plane started");
			this.valid = true;
		}
	}

	private void Update()
	{
		if (this.valid)
		{
			this.mt.forward = this.to.position - base.transform.position;
			this.mt.position += Time.deltaTime * this.mt.forward * 80f;
			if ((this.mt.position - this.to.position).sqrMagnitude < 200f)
			{
				UnityEngine.Debug.Log("plane destroyed");
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	public Transform from;

	public Transform to;

	private Transform mt;

	private bool valid;
}
