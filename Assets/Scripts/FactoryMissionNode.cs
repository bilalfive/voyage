using System;
using UnityEngine;

public class FactoryMissionNode : MonoBehaviour
{
	private void Start()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !this.completed)
		{
			this.completed = true;
			FactoryMission factoryMission = (FactoryMission)base.transform.root.gameObject.GetComponent(typeof(FactoryMission));
			factoryMission.CompleteNode(base.gameObject.transform);
		}
	}

	public bool completed;
}
