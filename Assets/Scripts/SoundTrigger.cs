using System;
using UnityEngine;

public class SoundTrigger : MonoBehaviour
{
	private void Start()
	{
		this.lastPlaytime = Time.timeSinceLevelLoad;
	}

	private void OnTriggerEnter()
	{
		if (!GetComponent<AudioSource>().isPlaying && Time.timeSinceLevelLoad - this.lastPlaytime > 10f)
		{
			GetComponent<AudioSource>().Play();
			this.lastPlaytime = Time.timeSinceLevelLoad;
		}
	}

	private float lastPlaytime;
}
