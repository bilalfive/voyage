using System;
using UnityEngine;

[ExecuteInEditMode]
public class ExiSpriteVA : MonoBehaviour
{
	private void Awake()
	{
		if (!this.cam_transform)
		{
			this.cam_transform = Camera.main.gameObject.transform;
		}
		this.myTransform = base.transform;
	}

	private void Update()
	{
		this.myTransform.LookAt(this.cam_transform);
	}

	private Transform cam_transform;

	private Transform myTransform;
}
