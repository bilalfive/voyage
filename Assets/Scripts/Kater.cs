using System;
using UnityEngine;

public class Kater : MonoBehaviour
{
	private void Start()
	{
		this.startPos = base.transform.position;
		this.startA = UnityEngine.Random.value * 2f;
	}

	private void FixedUpdate()
	{
		base.transform.position = new Vector3(this.startPos.x, this.startPos.y + 0.4f * Mathf.Sin(this.startA + 0.8f * Time.timeSinceLevelLoad), this.startPos.z);
	}

	private Vector3 startPos;

	private float startA;
}
