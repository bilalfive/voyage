using System;
using UnityEngine;

public class Migalka : MonoBehaviour
{
	private void Update()
	{
		base.transform.Rotate(0f, Time.deltaTime * 300f, 0f);
	}
}
