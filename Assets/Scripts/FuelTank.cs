using System;
using UnityEngine;

public class FuelTank : MonoBehaviour
{
	public float tankWeight
	{
		get
		{
			return this._tankWeight;
		}
		set
		{
			if (value <= 0f)
			{
				this._tankWeight = 0.001f;
			}
			else
			{
				this._tankWeight = value;
			}
		}
	}

	public float tankCapacity
	{
		get
		{
			return this._tankCapacity;
		}
		set
		{
			if (value < 0f)
			{
				this._tankCapacity = 0f;
			}
			else
			{
				this._tankCapacity = value;
			}
			if (this._currentFuel > this._tankCapacity)
			{
				this._currentFuel = this._tankCapacity;
			}
		}
	}

	public float currentFuel
	{
		get
		{
			return this._currentFuel;
		}
		set
		{
			if (value < 0f)
			{
				this._currentFuel = 0f;
			}
			else if (value > this.tankCapacity)
			{
				this._currentFuel = this.tankCapacity;
			}
			else
			{
				this._currentFuel = value;
			}
		}
	}

	public float fuelDensity
	{
		get
		{
			return this._fuelDensity;
		}
		set
		{
			if (value < 0f)
			{
				this._fuelDensity = 0f;
			}
			else
			{
				this._fuelDensity = value;
			}
		}
	}

	private void Start()
	{
		this.myTransform = base.transform;
		Transform parent = this.myTransform.parent;
		while (parent.GetComponent<Drivetrain>() == null)
		{
			parent = parent.parent;
		}
		this.drivetrain = parent.GetComponent<Drivetrain>();
		this.tankCapacity = this.tankCapacity;
		this.currentFuel = this.currentFuel;
		this.fuelDensity = this.fuelDensity;
		this.myTransform.gameObject.layer = this.drivetrain.transform.gameObject.layer;
		this.fuelTank = this.myTransform.gameObject.GetComponent<Rigidbody>();
		if (this.fuelTank == null)
		{
			this.fuelTank = this.myTransform.gameObject.AddComponent<Rigidbody>();
		}
		this.boxCollider = this.myTransform.gameObject.GetComponent<BoxCollider>();
		if (this.boxCollider == null)
		{
			this.boxCollider = this.myTransform.gameObject.AddComponent<BoxCollider>();
			this.boxCollider.size = new Vector3(0.7f, 0.25f, 0.6f);
		}
		this.fuelTank.drag = 0f;
		this.fuelTank.angularDrag = 0f;
		this.fuelTank.useGravity = true;
		this.fuelTank.isKinematic = false;
		FixedJoint fixedJoint = this.fuelTank.GetComponent<FixedJoint>();
		if (fixedJoint == null)
		{
			fixedJoint = this.fuelTank.gameObject.AddComponent<FixedJoint>();
		}
		fixedJoint.connectedBody = this.drivetrain.transform.GetComponent<Rigidbody>();
	}

	private void FixedUpdate()
	{
		if (this.tankCapacity > 0f && this.currentFuel >= 0f && this.drivetrain.rpm >= 20f)
		{
			this.currentFuel -= this.drivetrain.istantConsumption * Time.deltaTime * (1f / (float)this.drivetrain.fuelTanks.Length);
			this.currentFuel = Mathf.Clamp(this.currentFuel, 0f, this.currentFuel);
		}
		this.fuelTank.mass = this.currentFuel * this.fuelDensity + this.tankWeight;
	}

	private Rigidbody fuelTank;

	private BoxCollider boxCollider;

	private Drivetrain drivetrain;

	private Transform myTransform;

	public float _tankCapacity = 50f;

	public float _currentFuel = 50f;

	public float _tankWeight = 10f;

	public float _fuelDensity = 0.73722f;
}
