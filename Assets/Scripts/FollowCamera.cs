using System;
using UnityEngine;

public class FollowCamera : MonoBehaviour
{
	private void Start()
	{
		this.cam_transform = Camera.main.gameObject.transform;
		this.my_trans = base.gameObject.transform;
	}

	private void Update()
	{
		this.my_trans.position = this.cam_transform.position;
	}

	private Transform cam_transform;

	private Transform my_trans;
}
