using System;
using UnityEngine;

public class SkyFollow : MonoBehaviour
{
	private void Awake()
	{
		this.cam_tr = Camera.main.gameObject.transform;
		this.sky_tr = GameObject.Find("Sky").transform;
	}

	private void Update()
	{
		this.sky_tr.transform.position = this.cam_tr.position;
	}

	private Transform sky_tr;

	private Transform cam_tr;
}
