using System;
using UnityEngine;

[Serializable]
public class ShowOnlyOneWaterObject : MonoBehaviour
{
	public virtual void Awake()
	{
		this.UpdateVisibility();
	}

	public virtual void OnTriggerEnter()
	{
		this.near = true;
		this.UpdateVisibility();
	}

	public virtual void OnTriggerExit()
	{
		this.near = false;
		this.UpdateVisibility();
	}

	public virtual void UpdateVisibility()
	{
		this.nearWaterObject.GetComponent<Renderer>().enabled = this.near;
		this.farWaterObject.GetComponent<Renderer>().enabled = !this.near;
	}

	public virtual void Main()
	{
	}

	public GameObject nearWaterObject;

	public GameObject farWaterObject;

	public bool near;
}
