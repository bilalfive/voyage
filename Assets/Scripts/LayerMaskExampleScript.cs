using System;
using UnityEngine;

public class LayerMaskExampleScript : MonoBehaviour
{
	private void Start()
	{
		this.animator = base.GetComponent<Animator>();
	}

	private void Update()
	{
		if (this.weight == 1f && this.timerBool)
		{
			this.startTime = Time.time;
			this.timerBool = false;
		}
		else if (this.weight == 0f && !this.timerBool)
		{
			this.startTime = Time.time;
			this.timerBool = true;
		}
		this.timer = (Time.time - this.startTime) * 0.7f;
		if (this.timerBool)
		{
			this.weight = Mathf.Lerp(0f, 1f, this.timer);
		}
		else
		{
			this.weight = Mathf.Lerp(1f, 0f, this.timer);
		}
		this.animator.SetLayerWeight(1, this.weight);
	}

	private Animator animator;

	public float weight;

	public float startTime;

	public float timer;

	public bool timerBool = true;
}
