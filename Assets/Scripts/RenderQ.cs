using System;
using UnityEngine;

public class RenderQ : MonoBehaviour
{
	private void Awake()
	{
		this.mat.renderQueue = this.Queue;
	}

	public Material mat;

	public int Queue = 4000;
}
