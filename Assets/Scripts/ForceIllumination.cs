using System;
using UnityEngine;

public class ForceIllumination : MonoBehaviour
{
	private void Start()
	{
		GetComponent<Renderer>().material.SetFloat("_EmissionLM", 4f);
	}

	private void Update()
	{
	}
}
