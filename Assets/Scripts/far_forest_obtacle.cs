using System;
using UnityEngine;

public class far_forest_obtacle : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (this.car)
		{
			base.transform.position = this.car.position + new Vector3(0f, -2f, 150f);
		}
	}

	public Transform car;
}
