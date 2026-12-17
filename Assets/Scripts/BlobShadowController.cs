using System;
using UnityEngine;

public class BlobShadowController : MonoBehaviour
{
	private void Start()
	{
		this.mTranform = base.transform;
	}

	private void Update()
	{
		this.mTranform.position = this.mTranform.parent.position + Vector3.up * 8.246965f;
		this.mTranform.rotation = Quaternion.LookRotation(-Vector3.up, this.mTranform.parent.forward);
	}

	private Transform mTranform;
}
