using System;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class TOD_RenderAtNight : MonoBehaviour
{
	protected void Start()
	{
		this.rendererComponent = base.GetComponent<Renderer>();
		this.rendererComponent.enabled = TOD_Sky.Instance.IsNight;
	}

	protected void Update()
	{
		this.rendererComponent.enabled = TOD_Sky.Instance.IsNight;
	}

	private Renderer rendererComponent;
}
