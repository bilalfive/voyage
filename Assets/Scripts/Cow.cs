using System;
using UnityEngine;

public class Cow : MonoBehaviour
{
	private void Start()
	{
		base.gameObject.GetComponent<Animation>().Play(this.defaultAnimation);
	}

	private void OnTriggerEnter()
	{
		if (this.live)
		{
			this.live = false;
			base.gameObject.GetComponent<Animation>().CrossFade("death");
			GetComponent<AudioSource>().Play();
		}
	}

	public string defaultAnimation;

	public bool live = true;
}
