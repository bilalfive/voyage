using System;
using UnityEngine;

public class RainFollow : MonoBehaviour
{
	private void Awake()
	{
		this.tr = base.gameObject.transform;
		this.cam_tr = Camera.main.gameObject.transform;
	}

	private void Update()
	{
		this.tr.position = this.cam_tr.position + this.cam_tr.forward * 30f;
	}

	private Transform tr;

	private Transform cam_tr;
}
