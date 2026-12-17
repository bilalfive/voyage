using System;
using UnityEngine;

public class DisableObjects : MonoBehaviour
{
	private void Start()
	{
		Component[] componentsInChildren = this.theObject.transform.GetComponentsInChildren(typeof(Renderer));
		this.renders = new Renderer[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			this.renders[i] = (componentsInChildren[i] as Renderer);
		}
		if (this.renders == null)
		{
			this.renders = new Renderer[0];
		}
	}

	private void OnTriggerEnter()
	{
		foreach (Renderer renderer in this.renders)
		{
			renderer.enabled = false;
		}
	}

	private void OnTriggerExit()
	{
		foreach (Renderer renderer in this.renders)
		{
			renderer.enabled = true;
		}
	}

	public GameObject theObject;

	private Renderer[] renders;
}
