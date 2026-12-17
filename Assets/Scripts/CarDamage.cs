using System;
using UnityEngine;

public class CarDamage : MonoBehaviour
{
	private void Start()
	{
		this.myTransform = base.transform;
		this.body = GetComponent<Rigidbody>();
		if (this.meshFilters.Length == 0)
		{
			this.m_meshFilters = base.GetComponentsInChildren<MeshFilter>();
			int num = 0;
			this.i = 0;
			while (this.i < this.m_meshFilters.Length)
			{
				if (this.m_meshFilters[this.i].GetComponent<Collider>() == null)
				{
					num++;
				}
				this.i++;
			}
			this.meshFilters = new MeshFilter[num];
			num = 0;
			this.i = 0;
			while (this.i < this.m_meshFilters.Length)
			{
				if (this.m_meshFilters[this.i].GetComponent<Collider>() == null)
				{
					this.meshFilters[num] = this.m_meshFilters[this.i];
					num++;
				}
				this.i++;
			}
		}
		if (this.meshCollider != null)
		{
			this.colliderVerts = this.meshCollider.sharedMesh.vertices;
		}
		this.LoadoriginalMeshData();
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.gameObject.tag == "Body" || transform.gameObject.name == "Body" || transform.gameObject.name == "body")
			{
				this.GObody = transform.gameObject;
			}
		}
		if (this.GObody)
		{
			this.sign = Mathf.Cos(this.GObody.transform.localEulerAngles.y * 0.0174532924f);
			if (this.GObody.transform.localEulerAngles.x != 0f)
			{
				this.rot = Quaternion.AngleAxis(this.GObody.transform.localEulerAngles.x * 3f, Vector3.right);
			}
		}
		this.carDynamics = base.GetComponent<CarDynamics>();
		this.axles = base.GetComponent<Axles>();
		this.wheelLayer = this.axles.allWheels[0].transform.gameObject.layer;
		this.carLayer = base.transform.gameObject.layer;
	}

	private void LoadoriginalMeshData()
	{
		this.originalMeshData = new CarDamage.permaVertsColl[this.meshFilters.Length];
		this.i = 0;
		while (this.i < this.meshFilters.Length)
		{
			this.originalMeshData[this.i].permaVerts = this.meshFilters[this.i].mesh.vertices;
			this.i++;
		}
	}

	private void Update()
	{
		if (!this.sleep && this.repair && this.bounceBackSpeed > 0f)
		{
			this.sleep = true;
			for (int i = 0; i < this.meshFilters.Length; i++)
			{
				Vector3[] vertices = this.meshFilters[i].mesh.vertices;
				if (this.originalMeshData == null)
				{
					this.LoadoriginalMeshData();
				}
				for (int j = 0; j < vertices.Length; j++)
				{
					vertices[j] += (this.originalMeshData[i].permaVerts[j] - vertices[j]) * (Time.deltaTime * this.bounceBackSpeed);
					if ((this.originalMeshData[i].permaVerts[j] - vertices[j]).magnitude >= this.bounceBackSleepCap)
					{
						this.sleep = false;
					}
				}
				this.meshFilters[i].mesh.vertices = vertices;
				this.meshFilters[i].mesh.RecalculateNormals();
				this.meshFilters[i].mesh.RecalculateBounds();
			}
			if (this.meshCollider != null)
			{
				Mesh mesh = new Mesh();
				mesh.vertices = this.colliderVerts;
				mesh.triangles = this.meshCollider.sharedMesh.triangles;
				mesh.RecalculateNormals();
				mesh.RecalculateBounds();
				this.meshCollider.sharedMesh = mesh;
				this.body.centerOfMass = this.carDynamics.centerOfMass.localPosition;
			}
			if (this.sleep)
			{
				this.repair = false;
			}
		}
		if (Application.isEditor)
		{
			this.YforceDamp = Mathf.Clamp01(this.YforceDamp);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.contacts.Length > 0 && this.myTransform != null)
		{
			Vector3 vector = collision.relativeVelocity;
			vector *= 1f - Mathf.Abs(Vector3.Dot(this.myTransform.up, collision.contacts[0].normal)) * this.YforceDamp;
			float num = Mathf.Abs(Vector3.Dot(collision.contacts[0].normal, vector.normalized));
			if (vector.magnitude * num >= this.minForce)
			{
				this.sleep = false;
				this.vec = this.myTransform.InverseTransformDirection(vector) * this.multiplier * 0.1f;
				if (this.originalMeshData == null)
				{
					this.LoadoriginalMeshData();
				}
				for (int i = 0; i < this.meshFilters.Length; i++)
				{
					if (this.meshFilters[i].gameObject.layer != this.wheelLayer || this.carLayer == this.wheelLayer)
					{
						this.DeformMesh(this.meshFilters[i].mesh, this.originalMeshData[i].permaVerts, collision, num, this.meshFilters[i].transform, this.sign, this.rot);
					}
				}
				if (this.meshCollider != null)
				{
					Mesh mesh = new Mesh();
					mesh.vertices = this.meshCollider.sharedMesh.vertices;
					mesh.triangles = this.meshCollider.sharedMesh.triangles;
					this.DeformMesh(mesh, this.colliderVerts, collision, num, this.meshCollider.transform, 1f, Quaternion.identity);
					this.meshCollider.sharedMesh = mesh;
					this.meshCollider.sharedMesh.RecalculateNormals();
					this.meshCollider.sharedMesh.RecalculateBounds();
					this.body.centerOfMass = this.carDynamics.centerOfMass.localPosition;
				}
			}
		}
	}

	private void DeformMesh(Mesh mesh, Vector3[] originalMesh, Collision collision, float cos, Transform meshTransform, float sign, Quaternion rot)
	{
		Vector3[] vertices = mesh.vertices;
		foreach (ContactPoint contactPoint in collision.contacts)
		{
			Vector3 a = meshTransform.InverseTransformPoint(contactPoint.point);
			for (int j = 0; j < vertices.Length; j++)
			{
				if ((a - vertices[j]).magnitude < this.deformRadius)
				{
					vertices[j] += rot * (this.vec * (this.deformRadius - (a - vertices[j]).magnitude) / this.deformRadius * cos + UnityEngine.Random.onUnitSphere * this.deformNoise) * sign;
					if (this.maxDeform > 0f && (vertices[j] - originalMesh[j]).magnitude > this.maxDeform)
					{
						vertices[j] = originalMesh[j] + (vertices[j] - originalMesh[j]).normalized * this.maxDeform;
					}
				}
			}
		}
		mesh.vertices = vertices;
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
	}

	public MeshCollider meshCollider;

	public MeshFilter[] meshFilters;

	private MeshFilter[] m_meshFilters;

	public float deformNoise = 0.005f;

	public float deformRadius = 0.5f;

	private float bounceBackSleepCap = 0.002f;

	public float bounceBackSpeed = 2f;

	private Vector3[] colliderVerts;

	private CarDamage.permaVertsColl[] originalMeshData;

	private bool sleep = true;

	public float maxDeform = 0.5f;

	private float minForce = 5f;

	public float multiplier = 0.1f;

	public float YforceDamp = 1f;

	[HideInInspector]
	public bool repair;

	private Vector3 vec;

	private Transform trs;

	private Transform myTransform;

	private GameObject GObody;

	private CarDynamics carDynamics;

	private Axles axles;

	private Rigidbody body;

	private float sign = 1f;

	private Quaternion rot = Quaternion.identity;

	private int wheelLayer;

	private int carLayer;

	private int i;

	private struct permaVertsColl
	{
		public Vector3[] permaVerts;
	}
}
