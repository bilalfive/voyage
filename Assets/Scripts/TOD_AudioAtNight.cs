using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class TOD_AudioAtNight : MonoBehaviour
{
	protected void Start()
	{
		this.audioComponent = base.GetComponent<AudioSource>();
		this.audioVolume = this.audioComponent.volume;
		this.audioComponent.enabled = TOD_Sky.Instance.IsNight;
	}

	protected void Update()
	{
		int num = (!TOD_Sky.Instance.IsNight) ? -1 : 1;
		this.lerpTime = Mathf.Clamp01(this.lerpTime + (float)num * Time.deltaTime / this.fadeTime);
		this.audioComponent.volume = Mathf.Lerp(0f, this.audioVolume, this.lerpTime);
		this.audioComponent.enabled = (this.audioComponent.volume > 0f);
	}

	public float fadeTime = 1f;

	private float lerpTime;

	private AudioSource audioComponent;

	private float audioVolume;
}
