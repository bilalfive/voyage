using System;
using UnityEngine;

public class TestRotarion : MonoBehaviour
{
	private void Start()
	{
	}

	private void FixedUpdate()
	{
		base.transform.Rotate(0f, Time.fixedDeltaTime * 10f, 0f);
	}
}
