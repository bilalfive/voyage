using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class IKControl : MonoBehaviour
{
	private void Start()
	{
		this.animator = base.GetComponent<Animator>();
	}

	private void OnAnimatorIK()
	{
		if (this.animator)
		{
			if (this.ikActive)
			{
				if (this.lookObj != null)
				{
					this.animator.SetLookAtWeight(1f);
					this.animator.SetLookAtPosition(this.lookObj.position);
				}
				if (this.rightHandObj != null)
				{
					this.animator.SetIKPositionWeight(AvatarIKGoal.RightHand, 1f);
					this.animator.SetIKRotationWeight(AvatarIKGoal.RightHand, 1f);
					this.animator.SetIKPosition(AvatarIKGoal.RightHand, this.rightHandObj.position);
					this.animator.SetIKRotation(AvatarIKGoal.RightHand, this.rightHandObj.rotation);
				}
			}
			else
			{
				this.animator.SetIKPositionWeight(AvatarIKGoal.RightHand, 0f);
				this.animator.SetIKRotationWeight(AvatarIKGoal.RightHand, 0f);
				this.animator.SetLookAtWeight(0f);
			}
		}
	}

	protected Animator animator;

	public bool ikActive;

	public Transform rightHandObj;

	public Transform lookObj;
}
