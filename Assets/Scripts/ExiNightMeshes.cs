using System;
using UnityEngine;

public class ExiNightMeshes : MonoBehaviour
{
	private void Start()
	{
		this.hw = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		this.isNight = this.hw.isNight;
		foreach (Transform transform in this.nightMeshes)
		{
			transform.gameObject.SetActive(this.isNight);
		}
	}

	private void Update()
	{
		if (this.hw.isNight != this.isNight)
		{
			this.isNight = this.hw.isNight;
			foreach (Transform transform in this.nightMeshes)
			{
				transform.gameObject.SetActive(this.isNight);
			}
		}
	}

	public Transform[] nightMeshes;

	private Highway hw;

	private bool isNight = true;
}
