using System;
using UnityEngine;

public abstract class PropsUnityObject : MonoBehaviour
{
	public GameObject GameObject
	{
		get
		{
			if (this.ourGameObject == null)
			{
				this.ourGameObject = base.gameObject;
			}
			return this.ourGameObject;
		}
	}

	public Transform Transform
	{
		get
		{
			if (this.ourTransform == null)
			{
				this.ourTransform = base.transform;
			}
			return this.ourTransform;
		}
	}

	public Vector3 Position
	{
		get
		{
			return this.Transform.position;
		}
		set
		{
			this.Transform.position = value;
		}
	}

	public bool IsMoving
	{
		get
		{
			return this.isMoving;
		}
		set
		{
			this.isMoving = value;
		}
	}

	public Rigidbody Rigidbody
	{
		get
		{
			if (this.ourRigidbody == null)
			{
				this.ourRigidbody = GetComponent<Rigidbody>();
			}
			return this.ourRigidbody;
		}
	}

	public Collider Collider
	{
		get
		{
			if (this.ourCollider == null)
			{
				this.ourCollider = GetComponent<Collider>();
			}
			return this.ourCollider;
		}
	}

	public Animation Animation
	{
		get
		{
			if (this.ourAnimation == null)
			{
				this.ourAnimation = GetComponent<Animation>();
			}
			return this.ourAnimation;
		}
	}

	public Renderer Renderer
	{
		get
		{
			if (this.ourRenderer == null)
			{
				Transform transform = this.Transform.Find("JNT_Root");
				if (transform != null)
				{
					this.ourRenderer = transform.GetComponent<Renderer>();
				}
			}
			return this.ourRenderer;
		}
	}

	public Vector3 CenterPoint
	{
		get
		{
			if (this.Renderer != null)
			{
				return this.Renderer.bounds.center;
			}
			return this.Position;
		}
	}

	public Transform RightHand
	{
		get
		{
			if (this.ourRightHand == null)
			{
				this.ourRightHand = this.FindChild(this.Transform, "JNT_R_Hand");
			}
			if (this.ourRightHand == null)
			{
				return this.Transform;
			}
			return this.ourRightHand;
		}
	}

	public Transform LeftHand
	{
		get
		{
			if (this.ourLeftHand == null)
			{
				this.ourLeftHand = this.FindChild(this.Transform, "JNT_L_Hand");
			}
			if (this.ourLeftHand == null)
			{
				return this.Transform;
			}
			return this.ourLeftHand;
		}
	}

	private Transform FindChild(Transform currentTransform, string argName)
	{
		if (currentTransform.name == argName)
		{
			return currentTransform;
		}
		if (currentTransform.childCount != 0)
		{
			foreach (object obj in currentTransform)
			{
				Transform currentTransform2 = (Transform)obj;
				Transform transform = this.FindChild(currentTransform2, argName);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		return null;
	}

	private GameObject ourGameObject;

	private Transform ourTransform;

	private Rigidbody ourRigidbody;

	private Collider ourCollider;

	private Animation ourAnimation;

	private Renderer ourRenderer;

	private bool isMoving;

	private Transform ourRightHand;

	private Transform ourLeftHand;
}
