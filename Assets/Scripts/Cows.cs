using System;
using UnityEngine;

public class Cows : MonoBehaviour
{
	private void Start()
	{
		this.lastPlaytime = Time.timeSinceLevelLoad;
	}

	private void OnTriggerEnter()
	{
		foreach (Cow cow in this.cows)
		{
			if (!cow.live)
			{
				return;
			}
		}
		if (!GetComponent<AudioSource>().isPlaying && Time.timeSinceLevelLoad - this.lastPlaytime > 10f)
		{
			GetComponent<AudioSource>().Play();
			this.lastPlaytime = Time.timeSinceLevelLoad;
		}
	}

	public Cow[] cows;

	private float lastPlaytime;
}
