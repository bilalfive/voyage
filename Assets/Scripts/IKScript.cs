using System;
using UnityEngine;

public class IKScript : MonoBehaviour
{
	private void Start()
	{
		this.animator = base.GetComponent<Animator>();
	}

	private void OnAnimatorIK(int layerIndex)
	{
		this.LHandWeight = this.animator.GetFloat("LHandWeight");
		this.animator.SetIKPosition(AvatarIKGoal.LeftHand, this.LHandPos1.position);
		this.animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, this.LHandWeight);
	}

	public Animator animator;

	public Transform LHandPos1;

	public float LHandWeight;
}
