using System;
using UnityEngine;

internal class Noise
{
	public Noise(float speed)
	{
		this.seed = new Vector2(UnityEngine.Random.value, UnityEngine.Random.value);
		this.speed = speed;
	}

	public float Update()
	{
		this.seed += Vector2.one * this.speed * Time.deltaTime;
		return Mathf.PerlinNoise(this.seed.x, this.seed.y) * 2f - 1f;
	}

	private Vector2 seed;

	private float speed;
}
