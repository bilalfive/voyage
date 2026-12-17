using System;
using UnityEngine;

public class vint_rotator : MonoBehaviour
{
	private void Start()
	{
		this.tr = base.transform;
	}

	private void Update()
	{
		this.tr.Rotate(0f, Time.deltaTime * 10000.05f, 0f);
	}

	private Transform tr;
}
