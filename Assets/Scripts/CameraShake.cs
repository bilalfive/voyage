using System;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
	private void Start()
	{
		this.myTransform = base.transform;
		this.initPos = this.myTransform.position;
		this.noiseBigX = new Noise(this.bigSpeed);
		this.noiseBigY = new Noise(this.bigSpeed);
		this.noiseSmallX = new Noise(this.smallSpeed);
		this.noiseSmallY = new Noise(this.smallSpeed);
	}

	private void Update()
	{
		this.myTransform.position = this.initPos + new Vector3(this.noiseBigX.Update() * this.bigRadius + this.noiseSmallX.Update() * this.smallRadius, this.noiseBigY.Update() * this.bigRadius + this.noiseSmallY.Update() * this.smallRadius, 0f);
	}

	private Transform myTransform;

	private Vector3 initPos;

	public float bigRadius = 3f;

	public float bigSpeed = 0.5f;

	public float smallRadius = 0.5f;

	public float smallSpeed = 2f;

	private Noise noiseBigX;

	private Noise noiseBigY;

	private Noise noiseSmallX;

	private Noise noiseSmallY;
}
