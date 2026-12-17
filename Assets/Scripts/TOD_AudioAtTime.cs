using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class TOD_AudioAtTime : MonoBehaviour
{
	protected void Start()
	{
		this.audioComponent = base.GetComponent<AudioSource>();
	}

	protected void Update()
	{
		this.audioComponent.volume = this.Volume.Evaluate(TOD_Sky.Instance.Cycle.Hour);
		this.audioComponent.enabled = (this.audioComponent.volume > 0f);
	}

	public AnimationCurve Volume = new AnimationCurve
	{
		keys = new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(12f, 1f),
			new Keyframe(24f, 0f)
		}
	};

	private AudioSource audioComponent;
}
