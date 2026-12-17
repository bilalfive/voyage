using System;
using UnityEngine;

public class BirdsBehaviour : MonoBehaviour
{
	private void Start()
	{
		if (QualitySettings.GetQualityLevel() < 3)
		{
			base.enabled = false;
			return;
		}
		this.birdTimer = (float)UnityEngine.Random.Range(2, 5);
	}

	private void Update()
	{
		if (this.birdTimer < Time.time)
		{
			this.StartBirds();
		}
	}

	private void StartBirds()
	{
		Transform transform = (Transform)UnityEngine.Object.Instantiate(this.birdsPrefab, base.transform.position, base.transform.rotation);
		this.animator = (transform.GetComponentInChildren(typeof(ParticleAnimator)) as ParticleAnimator);
		this.animator.force = new Vector3(0f, UnityEngine.Random.Range(-0.3f, 0.3f), 0f);
		this.emitter = (transform.GetComponentInChildren(typeof(ParticleEmitter)) as ParticleEmitter);
		this.emitter.emit = true;
		this.birdTimer = Time.time + (float)UnityEngine.Random.Range(5, 20);
	}

	public Transform birdsPrefab;

	private float birdTimer;

	private ParticleAnimator animator;

	private ParticleEmitter emitter;
}
