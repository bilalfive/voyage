using System;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class TOD_RenderAtDay : MonoBehaviour
{
	protected void Start()
	{
		this.rendererComponent = base.GetComponent<Renderer>();
		this.rendererComponent.enabled = TOD_Sky.Instance.IsDay;
	}

	protected void Update()
	{
		this.rendererComponent.enabled = TOD_Sky.Instance.IsDay;
	}

	private Renderer rendererComponent;
}
