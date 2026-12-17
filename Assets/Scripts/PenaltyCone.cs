using System;
using UnityEngine;

public class PenaltyCone : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.contacts[0].otherCollider.tag == "Player" && !this.collided)
		{
			this.collided = true;
			FactoryMission factoryMission = (FactoryMission)base.transform.root.gameObject.GetComponent(typeof(FactoryMission));
			factoryMission.HitPenaltyCone();
		}
	}

	private bool collided;
}
