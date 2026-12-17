using System;
using UnityEngine;

public class SteerWheelIKControl : MonoBehaviour
{
	private void Start()
	{
		this.right_hand_pause_start = Time.timeSinceLevelLoad - 1f;
	}

	private void OnAnimatorIK()
	{
		if (this.animator)
		{
			this.right_last_hand_index = this.right_hand_index;
			this.righthand = this.PosForRightHand();
			if (this.right_hand_index != this.right_last_hand_index)
			{
				this.right_hand_pause_start = Time.timeSinceLevelLoad;
			}
			this.r_delta = Time.timeSinceLevelLoad - this.right_hand_pause_start;
			if (this.r_delta < 0.25f)
			{
				this.RH_IK_weight = 1f - this.r_delta * 4f;
			}
			else if (this.r_delta > 0.25f && this.r_delta < 0.5f)
			{
				this.RH_IK_weight = (this.r_delta - 0.25f) * 4f;
			}
			else
			{
				this.RH_IK_weight = 1f;
			}
			if (this.righthand && this.rightHandObj != null)
			{
				this.animator.SetIKPositionWeight(AvatarIKGoal.RightHand, this.RH_IK_weight);
				this.animator.SetIKRotationWeight(AvatarIKGoal.RightHand, this.RH_IK_weight);
				this.animator.SetIKPosition(AvatarIKGoal.RightHand, this.right_hand_pos);
				this.animator.SetIKRotation(AvatarIKGoal.RightHand, this.right_hand_rot);
			}
			this.left_last_hand_index = this.left_hand_index;
			this.lefthand = this.PosForLeftHand();
			if (this.left_hand_index != this.left_last_hand_index)
			{
				this.left_hand_pause_start = Time.timeSinceLevelLoad;
			}
			this.l_delta = Time.timeSinceLevelLoad - this.left_hand_pause_start;
			if (this.l_delta < 0.25f)
			{
				this.LH_IK_weight = 1f - this.l_delta * 4f;
			}
			else if (this.l_delta > 0.25f && this.l_delta < 0.5f)
			{
				this.LH_IK_weight = (this.l_delta - 0.25f) * 4f;
			}
			else
			{
				this.LH_IK_weight = 1f;
			}
			if (this.lefthand && this.leftHandObj != null)
			{
				this.animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, this.LH_IK_weight);
				this.animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, this.LH_IK_weight);
				this.animator.SetIKPosition(AvatarIKGoal.LeftHand, this.left_hand_pos);
				this.animator.SetIKRotation(AvatarIKGoal.LeftHand, this.left_hand_rot);
			}
		}
	}

	private bool PosForRightHand()
	{
		bool flag = false;
		for (int i = 0; i < this.rightHandObj.Length; i++)
		{
			if (SteerWheelIKControl.getRelativePosition(this.SteeringCenter, this.rightHandObj[i].position).x < 0f)
			{
				this.right_hand_pos = this.rightHandObj[i].position;
				this.right_hand_rot = this.rightHandObj[i].rotation;
				this.right_hand_index = i;
				flag = true;
			}
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	private bool PosForLeftHand()
	{
		bool flag = false;
		for (int i = 0; i < this.leftHandObj.Length; i++)
		{
			if (SteerWheelIKControl.getRelativePosition(this.SteeringCenter, this.leftHandObj[i].position).x > 0f)
			{
				this.left_hand_pos = this.leftHandObj[i].position;
				this.left_hand_rot = this.leftHandObj[i].rotation;
				this.left_hand_index = i;
				flag = true;
			}
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	public static Vector3 getRelativePosition(Transform origin, Vector3 position)
	{
		Vector3 lhs = position - origin.position;
		Vector3 zero = Vector3.zero;
		zero.x = Vector3.Dot(lhs, origin.right.normalized);
		zero.y = Vector3.Dot(lhs, origin.up.normalized);
		zero.z = Vector3.Dot(lhs, origin.forward.normalized);
		return zero;
	}

	public Animator animator;

	public bool righthand;

	public bool newrighthand;

	public Transform[] rightHandObj;

	public Transform SteeringCenter;

	private Vector3 right_hand_pos;

	private Quaternion right_hand_rot;

	public float right_hand_pause_start;

	private int right_hand_index;

	private int right_last_hand_index;

	private float RH_IK_weight;

	private float r_delta;

	public bool lefthand;

	public bool newlefthand;

	public Transform[] leftHandObj;

	private Vector3 left_hand_pos;

	private Quaternion left_hand_rot;

	public float left_hand_pause_start;

	private int left_hand_index;

	private int left_last_hand_index;

	private float LH_IK_weight;

	private float l_delta;
}
