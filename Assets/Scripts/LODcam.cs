using System;
using UnityEngine;

public class LODcam : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		Camera.main.layerCullDistances = this.lodDistances;
	}

	public float[] lodDistances = new float[32];
}
