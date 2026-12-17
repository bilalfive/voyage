using System;
using UnityEngine;

public class PlaneTrigger : MonoBehaviour
{
	private void OnTriggerEnter()
	{
		if (!this.validated)
		{
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(this.plane, this.from.position, Quaternion.FromToRotation(this.from.position, this.to.position));
			ExiPlane exiPlane = (ExiPlane)gameObject.GetComponent(typeof(ExiPlane));
			exiPlane.from = this.from;
			exiPlane.to = this.to;
			exiPlane.Validate();
			this.validated = true;
		}
	}

	public GameObject plane;

	public Transform from;

	public Transform to;

	private bool validated;
}
