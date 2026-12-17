using System;
using UnityEngine;

public class ExiWheel : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		this.cc++;
		if (this.cc > 1)
		{
			this.cc = 0;
		}
	}

	public GameObject wheelMesh;

	private int cc;
}
