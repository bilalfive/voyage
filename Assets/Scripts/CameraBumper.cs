using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
internal class CameraBumper
{
	private GameObject Bumper
	{
		get
		{
			if (this.ourBumper == null)
			{
				this.ourBumper = new GameObject("Bumper");
			}
			return this.ourBumper;
		}
		set
		{
			this.ourBumper = value;
		}
	}

	private DetectionTrigger DetectionTrigger
	{
		get
		{
			if (this.ourDetectionTrigger == null)
			{
				this.ourDetectionTrigger = (this.Bumper.AddComponent(typeof(DetectionTrigger)) as DetectionTrigger);
			}
			return this.ourDetectionTrigger;
		}
	}

	public CameraBumper.CollisionType Collision
	{
		get
		{
			return this.collisionType;
		}
		set
		{
			this.collisionType = value;
		}
	}

	public float DistanceCheck
	{
		get
		{
			return this.distanceCheck;
		}
		set
		{
			this.distanceCheck = value;
		}
	}

	public float NewCameraHeight
	{
		get
		{
			return this.newCameraHeight;
		}
		set
		{
			this.newCameraHeight = value;
		}
	}

	public Vector3 Offset
	{
		get
		{
			return this.offset;
		}
		set
		{
			this.offset = value;
		}
	}

	public List<Transform> Ignores
	{
		get
		{
			return this.ourIgnores;
		}
		set
		{
			this.ourIgnores = value;
		}
	}

	public List<Type> IgnoreTypes
	{
		get
		{
			return this.ourIgnoreTypes;
		}
		set
		{
			this.ourIgnoreTypes = value;
		}
	}

	private bool IsBumperHit(Transform argTarget, Transform argCamera)
	{
		CameraBumper.CollisionType collisionType = this.collisionType;
		if (collisionType == CameraBumper.CollisionType.Raycast)
		{
			Vector3 direction = argTarget.transform.TransformDirection(-1f * Vector3.forward);
			return Physics.Raycast(argTarget.TransformPoint(this.offset), direction, out this.hit, this.distanceCheck) && this.hit.transform != argTarget;
		}
		if (collisionType != CameraBumper.CollisionType.Collider)
		{
			return false;
		}
		this.Bumper.transform.position = argTarget.position + this.offset + -1f * argTarget.forward;
		this.DetectionTrigger.Ignores = this.Ignores;
		this.DetectionTrigger.IgnoreTypes = this.IgnoreTypes;
		return this.DetectionTrigger.IsTripped;
	}

	public Vector3 UpdatePosition(Transform argTarget, Transform argCamera, Vector3 argWantedPosition, float argT)
	{
		if (this.IsBumperHit(argTarget, argCamera))
		{
			argWantedPosition.x = this.hit.point.x;
			argWantedPosition.z = this.hit.point.z;
			argWantedPosition.y = Mathf.Lerp(this.hit.point.y + this.newCameraHeight, argWantedPosition.y, argT);
		}
		return argWantedPosition;
	}

	private RaycastHit hit;

	private bool isColliderHit;

	private GameObject ourBumper;

	private DetectionTrigger ourDetectionTrigger;

	[SerializeField]
	private CameraBumper.CollisionType collisionType = CameraBumper.CollisionType.Raycast;

	[SerializeField]
	private float distanceCheck = 2.5f;

	[SerializeField]
	private float newCameraHeight = 1f;

	[SerializeField]
	private Vector3 offset = Vector3.zero;

	private List<Transform> ourIgnores = new List<Transform>();

	private List<Type> ourIgnoreTypes = new List<Type>();

	public enum CollisionType
	{
		None,
		Raycast,
		Collider
	}
}
