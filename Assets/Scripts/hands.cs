using System;
using UnityEngine;

public class hands : MonoBehaviour
{
	private void Start()
	{
		this.SetLocations();
	}

	private void Update()
	{
		this.steerangle = this.wheel.current_steering_angle;
		if (this.steerangle < -340f)
		{
			this.steerangle = -340f;
		}
		if (this.steerangle > 340f)
		{
			this.steerangle = 340f;
		}
		this.rightHandAngle = -this.steerangle - 40f;
		if (this.steerangle < -190f)
		{
			this.rightHandAngle = -this.steerangle - 280f;
		}
		if (this.rightHandAngle < 0f)
		{
			this.rightHandAngle = 0f;
		}
		if (this.rightHandAngle > 60f)
		{
			this.rightHandAngle = 60f;
		}
		if (Time.timeSinceLevelLoad - this.rhandDownStarterTime < 0.7f)
		{
			this.rhandDownStarterK = this.handTimeFunction(Time.timeSinceLevelLoad - this.rhandDownStarterTime);
		}
		else
		{
			this.rhandDownStarterK = 0f;
		}
		if (Time.timeSinceLevelLoad - this.rhandDownTime < 0.7f)
		{
			this.rhandDownK = this.handTimeFunction(Time.timeSinceLevelLoad - this.rhandDownTime);
		}
		else
		{
			this.rhandDownK = 0f;
		}
		if (Time.timeSinceLevelLoad - this.lhandDownTime < 0.7f)
		{
			this.lhandDownK = this.handTimeFunction(Time.timeSinceLevelLoad - this.lhandDownTime);
		}
		else
		{
			this.lhandDownK = 0f;
		}
		if (!this.debug_update_locations)
		{
			this.UpdateLocations();
		}
		if (this.debug_update_locations)
		{
			this.SetLocations();
		}
	}

	private void FixedUpdate()
	{
	}

	private void OnAnimatorIK()
	{
		this.anim.SetIKPositionWeight(AvatarIKGoal.LeftHand, this.ikWeightLeft1);
		this.anim.SetIKPositionWeight(AvatarIKGoal.RightHand, this.ikWeightRight1);
		if (this.UseRightHandForLight)
		{
			this.anim.SetIKPosition(AvatarIKGoal.LeftHand, this.leftIkTarget.position);
			this.anim.SetIKPosition(AvatarIKGoal.RightHand, Vector3.Lerp(Vector3.Lerp(Vector3.Lerp(this.rightIkTarget.position, this.lightSwitchHandTarget.position, this.lhandDownK), this.gearBoxHandTarget.position, this.rhandDownK), this.rhandStarterTarget.position, this.rhandDownStarterK));
		}
		else
		{
			this.anim.SetIKPosition(AvatarIKGoal.LeftHand, Vector3.Lerp(this.leftIkTarget.position, this.lightSwitchHandTarget.position, this.lhandDownK));
			this.anim.SetIKPosition(AvatarIKGoal.RightHand, Vector3.Lerp(Vector3.Lerp(this.rightIkTarget.position, this.gearBoxHandTarget.position, this.rhandDownK), this.rhandStarterTarget.position, this.rhandDownStarterK));
		}
		this.anim.SetIKRotationWeight(AvatarIKGoal.LeftHand, this.ikWeightLeft1);
		this.anim.SetIKRotationWeight(AvatarIKGoal.RightHand, this.ikWeightRight1);
		if (this.UseRightHandForLight)
		{
			this.anim.SetIKRotation(AvatarIKGoal.LeftHand, this.leftIkTarget.rotation);
			this.anim.SetIKRotation(AvatarIKGoal.RightHand, Quaternion.Lerp(Quaternion.Lerp(Quaternion.Lerp(this.rightIkTarget.rotation, this.lightSwitchHandTarget.rotation, this.lhandDownK), this.gearBoxHandTarget.rotation, this.rhandDownK), this.rhandStarterTarget.rotation, this.rhandDownStarterK));
		}
		else
		{
			this.anim.SetIKRotation(AvatarIKGoal.LeftHand, Quaternion.Lerp(this.leftIkTarget.rotation, this.lightSwitchHandTarget.rotation, this.lhandDownK));
			this.anim.SetIKRotation(AvatarIKGoal.RightHand, Quaternion.Lerp(Quaternion.Lerp(this.rightIkTarget.rotation, this.gearBoxHandTarget.rotation, this.rhandDownK), this.rhandStarterTarget.rotation, this.rhandDownStarterK));
		}
	}

	private float handTimeFunction(float t)
	{
		float result = 0f;
		if (t < 0.2f)
		{
			result = 5f * t;
		}
		else if ((double)t > 0.2)
		{
			result = 0.7f - t * 2f;
		}
		return result;
	}

	private void SetLocations()
	{
		this.rightHandDefaulRot = this.rightIkTarget.localRotation;
		this.rightHandDefaultPos = this.rightIkTarget.localPosition;
		this.leftHandDefaulRot = this.leftIkTarget.localRotation;
		this.leftHandDefaultPos = this.leftIkTarget.localPosition;
		this.rightHandDefaulRot3 = this.rightIkTarget3.localRotation;
		this.rightHandDefaultPos3 = this.rightIkTarget3.localPosition;
		this.leftHandDefaulRot3 = this.leftIkTarget3.localRotation;
		this.leftHandDefaultPos3 = this.leftIkTarget3.localPosition;
		this.rightHandDefaulRot5 = this.rightIkTarget5.localRotation;
		this.rightHandDefaultPos5 = this.rightIkTarget5.localPosition;
		this.leftHandDefaulRot5 = this.leftIkTarget5.localRotation;
		this.leftHandDefaultPos5 = this.leftIkTarget5.localPosition;
	}

	private void UpdateLocations()
	{
		this.rightIkTarget.localRotation = this.rightHandDefaulRot;
		this.rightIkTarget.localPosition = this.rightHandDefaultPos;
		if (this.steerangle > 60f)
		{
			this.rightIkTarget.position = Vector3.Lerp(this.rightIkTarget.position, this.rightIkTarget2.position, this.steerangle / 30f - 2f);
			this.rightIkTarget.rotation = Quaternion.Lerp(this.rightIkTarget.rotation, this.rightIkTarget2.rotation, this.steerangle / 30f - 2f);
			this.anim.SetBool("rightOpen", true);
		}
		else
		{
			this.anim.SetBool("rightOpen", false);
		}
		if (this.steerangle > 90f)
		{
			this.rightIkTarget.position = Vector3.Lerp(this.rightIkTarget2.position, this.rightIkTarget3.position, this.steerangle / 30f - 3f);
			this.rightIkTarget.rotation = Quaternion.Lerp(this.rightIkTarget2.rotation, this.rightIkTarget3.rotation, this.steerangle / 30f - 3f);
		}
		if (this.steerangle > 110f)
		{
			this.anim.SetBool("rightOpen", false);
			this.rightIkTarget.localRotation = this.rightIkTarget3.localRotation * Quaternion.Euler(new Vector3(-60f, 0f, 30f));
			this.rightIkTarget.localPosition = this.rightIkTarget3.localPosition;
		}
		if (this.steerangle < -110f)
		{
			this.anim.SetBool("rightOpen", true);
			this.rightIkTarget.position = Vector3.Lerp(this.rightIkTarget.position, this.rightIkTarget4.position, -this.steerangle / 50f - 2f);
			this.rightIkTarget.rotation = Quaternion.Lerp(this.rightIkTarget.rotation, this.rightIkTarget4.rotation, -this.steerangle / 50f - 2f);
		}
		if (this.steerangle < -150f)
		{
			this.rightIkTarget.position = Vector3.Lerp(this.rightIkTarget.position, this.rightIkTarget5.position, -this.steerangle / 50f - 3f);
			this.rightIkTarget.rotation = Quaternion.Lerp(this.rightIkTarget.rotation, this.rightIkTarget5.rotation, -this.steerangle / 50f - 3f);
		}
		if (this.steerangle < -190f)
		{
			this.anim.SetBool("rightOpen", false);
			this.rightIkTarget5.localRotation = this.rightHandDefaulRot5 * Quaternion.Euler(new Vector3(-this.rightHandAngle, 0f, this.rightHandAngle * 0.5f));
			this.rightIkTarget5.localPosition = this.rightHandDefaultPos5;
		}
		if (this.steerangle > 200f)
		{
			this.rightHandAngle = this.steerangle - 260f;
			if (this.rightHandAngle > 0f)
			{
				this.rightHandAngle = 0f;
			}
			if (this.rightHandAngle < -60f)
			{
				this.rightHandAngle = -60f;
			}
			this.rightIkTarget.localRotation = this.rightHandDefaulRot3 * Quaternion.Euler(new Vector3(this.rightHandAngle, 0f, this.rightHandAngle * -0.5f));
			this.rightIkTarget.localPosition = this.rightHandDefaultPos3;
		}
		this.leftHandAngle = this.steerangle - 40f;
		if (this.steerangle > 190f)
		{
			this.leftHandAngle = this.steerangle - 280f;
		}
		if (this.leftHandAngle < 0f)
		{
			this.leftHandAngle = 0f;
		}
		if (this.leftHandAngle > 60f)
		{
			this.leftHandAngle = 60f;
		}
		if (Time.timeSinceLevelLoad - this.lhandDownTime < 1f)
		{
			this.lhandDownK = this.handTimeFunction(Time.timeSinceLevelLoad - this.lhandDownTime);
		}
		else
		{
			this.lhandDownK = 0f;
		}
		this.leftIkTarget.localRotation = this.leftHandDefaulRot;
		this.leftIkTarget.localPosition = this.leftHandDefaultPos;
		if (this.steerangle < -60f)
		{
			this.leftIkTarget.position = Vector3.Lerp(this.leftIkTarget.position, this.leftIkTarget2.position, -this.steerangle / 30f - 2f);
			this.leftIkTarget.rotation = Quaternion.Lerp(this.leftIkTarget.rotation, this.leftIkTarget2.rotation, -this.steerangle / 30f - 2f);
			this.anim.SetBool("leftOpen", true);
		}
		else
		{
			this.anim.SetBool("leftOpen", false);
		}
		if (this.steerangle < -90f)
		{
			this.leftIkTarget.position = Vector3.Lerp(this.leftIkTarget2.position, this.leftIkTarget3.position, -this.steerangle / 30f - 3f);
			this.leftIkTarget.rotation = Quaternion.Lerp(this.leftIkTarget2.rotation, this.leftIkTarget3.rotation, -this.steerangle / 30f - 3f);
		}
		if (this.steerangle < -110f)
		{
			this.anim.SetBool("leftOpen", false);
			this.leftIkTarget.localRotation = this.leftIkTarget3.localRotation * Quaternion.Euler(new Vector3(-60f, 0f, -30f));
			this.leftIkTarget.localPosition = this.leftIkTarget3.localPosition;
		}
		if (this.steerangle > 110f)
		{
			this.anim.SetBool("leftOpen", true);
			this.leftIkTarget.position = Vector3.Lerp(this.leftIkTarget.position, this.leftIkTarget4.position, this.steerangle / 50f - 2f);
			this.leftIkTarget.rotation = Quaternion.Lerp(this.leftIkTarget.rotation, this.leftIkTarget4.rotation, this.steerangle / 50f - 2f);
		}
		if (this.steerangle > 150f)
		{
			this.leftIkTarget.position = Vector3.Lerp(this.leftIkTarget.position, this.leftIkTarget5.position, this.steerangle / 50f - 3f);
			this.leftIkTarget.rotation = Quaternion.Lerp(this.leftIkTarget.rotation, this.leftIkTarget5.rotation, this.steerangle / 50f - 3f);
		}
		if (this.steerangle > 190f)
		{
			this.anim.SetBool("leftOpen", false);
			this.leftIkTarget5.localRotation = this.leftHandDefaulRot5 * Quaternion.Euler(new Vector3(-this.leftHandAngle, 0f, this.leftHandAngle * -0.5f));
			this.leftIkTarget5.localPosition = this.leftHandDefaultPos5;
		}
		if (this.steerangle < -200f)
		{
			this.leftHandAngle = this.steerangle + 260f;
			if (this.leftHandAngle > 60f)
			{
				this.leftHandAngle = 60f;
			}
			if (this.leftHandAngle < 0f)
			{
				this.leftHandAngle = 0f;
			}
			this.leftIkTarget.localRotation = this.leftHandDefaulRot3 * Quaternion.Euler(new Vector3(-this.leftHandAngle, 0f, this.leftHandAngle * -0.5f));
			this.leftIkTarget.localPosition = this.leftHandDefaultPos3;
		}
	}

	public Animator anim;

	private float ikWeightLeft1 = 1f;

	private float ikWeightRight1 = 1f;

	public Transform leftIkTarget;

	public Transform leftIkTarget2;

	public Transform leftIkTarget3;

	public Transform leftIkTarget4;

	public Transform leftIkTarget5;

	public Transform rightIkTarget;

	public Transform rightIkTarget2;

	public Transform rightIkTarget3;

	public Transform rightIkTarget4;

	public Transform rightIkTarget5;

	public Transform hintLeft;

	public Transform hintRight;

	public Transform gearBoxHandTarget;

	public Transform lightSwitchHandTarget;

	public Transform rhandStarterTarget;

	private float steerangle;

	private float rightHandAngle;

	private float leftHandAngle;

	private float test;

	private Quaternion rightHandDefaulRot;

	private Vector3 rightHandDefaultPos;

	private Quaternion leftHandDefaulRot;

	private Vector3 leftHandDefaultPos;

	private Quaternion rightHandDefaulRot3;

	private Vector3 rightHandDefaultPos3;

	private Quaternion leftHandDefaulRot3;

	private Vector3 leftHandDefaultPos3;

	private Quaternion rightHandDefaulRot5;

	private Vector3 rightHandDefaultPos5;

	private Quaternion leftHandDefaulRot5;

	private Vector3 leftHandDefaultPos5;

	public SteeringWheel wheel;

	public float rhandDownTime;

	public float lhandDownTime;

	public float rhandDownStarterTime;

	private float rhandDownK;

	public float rhandDownStarterK;

	private float lhandDownK;

	public bool UseRightHandForLight;

	public bool debug_update_locations;
}
