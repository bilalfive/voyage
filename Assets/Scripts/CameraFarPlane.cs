using System;
using UnityEngine;

public class CameraFarPlane : MonoBehaviour
{
	private void OnTriggerEnter()
	{
		Camera.main.farClipPlane = this.FarPlane;
	}

	public float FarPlane = 1000f;
}
