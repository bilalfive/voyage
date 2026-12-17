using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Triggers/DetectionTrigger")]
public class DetectionTrigger : MonoBehaviour
{
	private GameObject GameObject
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

	protected Collider Collider
	{
		get
		{
			if (this.ourCollider == null)
			{
				this.ourCollider = this.GetCollider();
				this.ourCollider.isTrigger = true;
			}
			return this.ourCollider;
		}
	}

	public DetectionTrigger.ColliderEnumType ColliderType
	{
		get
		{
			return this.colliderType;
		}
		set
		{
			this.colliderType = value;
		}
	}

	public Dictionary<int, Transform> Colliders
	{
		get
		{
			return this.ourColliders;
		}
		set
		{
			this.ourColliders = value;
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

	public void Awake()
	{
		if (this.Collider)
		{
		}
	}

	private void OnTriggerEnter(Collider argCollider)
	{
		UnityEngine.Debug.Log(argCollider.transform.GetInstanceID() + " " + argCollider.name);
		this.ourColliders.Add(argCollider.transform.GetInstanceID(), argCollider.transform);
	}

	private void OnTriggerExit(Collider argCollider)
	{
		this.ourColliders.Remove(argCollider.transform.GetInstanceID());
	}

	private void OnColliderEnter(Collision argCollider)
	{
		UnityEngine.Debug.Log(argCollider.transform.GetInstanceID() + " " + argCollider.transform.name);
		this.ourColliders.Add(argCollider.transform.GetInstanceID(), argCollider.transform);
	}

	private void OnColliderExit(Collision argCollider)
	{
		this.ourColliders.Remove(argCollider.transform.GetInstanceID());
	}

	private Collider GetCollider()
	{
		Collider collider = null;
		switch (this.colliderType)
		{
		case DetectionTrigger.ColliderEnumType.Box:
			collider = (base.GetComponent(typeof(BoxCollider)) as BoxCollider);
			if (collider == null)
			{
				collider = (this.GameObject.AddComponent(typeof(BoxCollider)) as BoxCollider);
			}
			break;
		case DetectionTrigger.ColliderEnumType.Capsule:
			collider = (base.GetComponent(typeof(CapsuleCollider)) as CapsuleCollider);
			if (collider == null)
			{
				collider = (this.GameObject.AddComponent(typeof(CapsuleCollider)) as CapsuleCollider);
			}
			break;
		case DetectionTrigger.ColliderEnumType.Sphere:
			collider = (base.GetComponent(typeof(SphereCollider)) as SphereCollider);
			if (collider == null)
			{
				collider = (this.GameObject.AddComponent(typeof(SphereCollider)) as SphereCollider);
			}
			break;
		case DetectionTrigger.ColliderEnumType.Wheel:
			collider = (base.GetComponent(typeof(WheelCollider)) as WheelCollider);
			if (collider == null)
			{
				collider = (this.GameObject.AddComponent(typeof(WheelCollider)) as WheelCollider);
			}
			break;
		case DetectionTrigger.ColliderEnumType.Mesh:
			collider = (base.GetComponent(typeof(MeshCollider)) as MeshCollider);
			if (collider == null)
			{
				collider = (this.GameObject.AddComponent(typeof(MeshCollider)) as MeshCollider);
			}
			break;
		}
		if (collider == null)
		{
			throw new Exception("Trigger Item Has No Collider");
		}
		return collider;
	}

	public bool IsTripped
	{
		get
		{
			if (this.ourColliders.Count == 0)
			{
				return false;
			}
			bool result = false;
			foreach (Transform item in this.ourColliders.Values)
			{
				if (!this.Ignores.Contains(item))
				{
					result = true;
				}
			}
			return result;
		}
	}

	private GameObject ourGameObject;

	protected Collider ourCollider;

	[SerializeField]
	private DetectionTrigger.ColliderEnumType colliderType = DetectionTrigger.ColliderEnumType.Sphere;

	private Dictionary<int, Transform> ourColliders = new Dictionary<int, Transform>();

	private List<Transform> ourIgnores = new List<Transform>();

	private List<Type> ourIgnoreTypes = new List<Type>();

	public enum ColliderEnumType
	{
		Box,
		Capsule,
		Sphere,
		Wheel,
		Mesh
	}
}
