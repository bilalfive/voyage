using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Axles))]
public class CarDynamics : MonoBehaviour
{
	private float RoundTo(float value, int precision)
	{
		int num = 1;
		for (int i = 1; i <= precision; i++)
		{
			num *= 10;
		}
		return Mathf.Round(value * (float)num) / (float)num;
	}

	public float GetCentrifugalAccel()
	{
		float num = 0f;
		foreach (Wheel wheel in this.axles.allWheels)
		{
			num += wheel.Fy;
		}
		return num * this.invAllWheelsLength / GetComponent<Rigidbody>().mass;
	}

	public void FixPhysX()
	{
		this.body.collisionDetectionMode = CollisionDetectionMode.Continuous;
		this.body.collisionDetectionMode = CollisionDetectionMode.Discrete;
		this.body.centerOfMass -= this.deltaCenterOfMass;
	}

	private void Awake()
	{
		this.body = GetComponent<Rigidbody>();
		this.originalCenterOfMass = this.body.centerOfMass;
		this.myTransform = base.transform;
		this.drivetrain = base.GetComponent<Drivetrain>();
		this.axisCarController = base.GetComponent<AxisCarController>();
		this.mouseCarcontroller = base.GetComponent<MouseCarController>();
		this.mobileCarController = base.GetComponent<MobileCarController>();
		this.brakeLights = base.GetComponent<BrakeLights>();
		this.dashBoard = this.myTransform.GetComponentInChildren<DashBoard>();
		this.steeringWheel = base.transform.GetComponentInChildren<SteeringWheel>();
		this.soundController = base.GetComponent<SoundController>();
		this.SetController(this.controller.ToString());
		this.axles = base.GetComponent<Axles>();
		this.invAllWheelsLength = 1f / (float)this.axles.allWheels.Length;
		this.fixedTimeStepScalar = 0.02f / Time.fixedDeltaTime;
		this.invFixedTimeStepScalar = 1f / this.fixedTimeStepScalar;
	}

	private void Start()
	{
		this.body.inertiaTensor *= this.inertiaFactor;
		this.axles.frontAxle.oldCamber = this.axles.frontAxle.camber;
		this.axles.rearAxle.oldCamber = this.axles.rearAxle.camber;
		foreach (Axle axle in this.axles.otherAxles)
		{
			axle.oldCamber = axle.camber;
		}
		this.SetCenterOfMass(null);
		this.SetWheelsParams();
		this.SetBrakes();
		this.SetTiresType();
		this.xlocalPosition_orig = this.xlocalPosition;
		this.ylocalPosition_orig = this.ylocalPosition;
		this.zlocalPosition_orig = this.zlocalPosition;
	}

	public Vector3 BoundingSize(Collider[] colliders)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		if (colliders.Length != 0)
		{
			foreach (Collider collider in colliders)
			{
				if (collider.gameObject.layer != LayerMask.NameToLayer("Wheel") && collider.transform.GetComponent<FuelTank>() == null)
				{
					num += collider.bounds.size.x;
					num2 += collider.bounds.size.y;
					num3 += collider.bounds.size.z;
				}
			}
		}
		return new Vector3(num, num2, num3);
	}

	public void SetCenterOfMass(Vector3? COGPosition = null)
	{
		if (this.centerOfMass == null)
		{
			this.centerOfMassObject = new GameObject("COG");
			this.centerOfMassObject.transform.parent = base.transform;
			this.centerOfMass = this.centerOfMassObject.transform;
			if (COGPosition != null)
			{
				Rigidbody rigidbody = GetComponent<Rigidbody>();
				Vector3 value = COGPosition.Value;
				this.centerOfMass.localPosition = value;
				rigidbody.centerOfMass = value;
			}
			else
			{
				this.centerOfMass.localPosition = GetComponent<Rigidbody>().centerOfMass;
			}
		}
		else
		{
			if (COGPosition != null)
			{
				Rigidbody rigidbody2 = GetComponent<Rigidbody>();
				Vector3 value = COGPosition.Value;
				this.centerOfMass.localPosition = value;
				rigidbody2.centerOfMass = value;
			}
			else
			{
				GetComponent<Rigidbody>().centerOfMass = this.centerOfMass.localPosition;
			}
			this.deltaCenterOfMass = this.originalCenterOfMass - this.centerOfMass.localPosition;
		}
		this.xlocalPosition = this.centerOfMass.localPosition.x;
		this.ylocalPosition = this.centerOfMass.localPosition.y;
		this.zlocalPosition = this.centerOfMass.localPosition.z;
	}

	public void SetBrakes()
	{
		this.frontRearBrakeBalance = Mathf.Clamp01(this.frontRearBrakeBalance);
		this.frontRearHandBrakeBalance = Mathf.Clamp01(this.frontRearHandBrakeBalance);
		foreach (Wheel wheel in this.axles.frontAxle.wheels)
		{
			wheel.brakeFrictionTorque = this.axles.frontAxle.brakeFrictionTorque * Mathf.Min(this.frontRearBrakeBalance, 0.5f) * 2f;
			wheel.handbrakeFrictionTorque = this.axles.frontAxle.handbrakeFrictionTorque * Mathf.Min(this.frontRearHandBrakeBalance, 0.5f) * 2f;
		}
		foreach (Wheel wheel2 in this.axles.rearAxle.wheels)
		{
			wheel2.brakeFrictionTorque = this.axles.rearAxle.brakeFrictionTorque * Mathf.Min(1f - this.frontRearBrakeBalance, 0.5f) * 2f;
			wheel2.handbrakeFrictionTorque = this.axles.rearAxle.handbrakeFrictionTorque * Mathf.Min(1f - this.frontRearHandBrakeBalance, 0.5f) * 2f;
		}
		foreach (Axle axle in this.axles.otherAxles)
		{
			foreach (Wheel wheel3 in axle.wheels)
			{
				wheel3.brakeFrictionTorque = axle.brakeFrictionTorque;
				wheel3.handbrakeFrictionTorque = axle.handbrakeFrictionTorque;
			}
		}
	}

	public void SetWheelsParams()
	{
		foreach (Wheel wheel in this.axles.frontAxle.wheels)
		{
			if (wheel != null)
			{
				wheel.forwardGripFactor = this.axles.frontAxle.forwardGripFactor;
				wheel.sidewaysGripFactor = this.axles.frontAxle.sidewaysGripFactor;
				wheel.suspensionTravel = this.axles.frontAxle.suspensionTravel;
				wheel.suspensionRate = this.axles.frontAxle.suspensionRate;
				wheel.bumpRate = this.axles.frontAxle.bumpRate;
				wheel.reboundRate = this.axles.frontAxle.reboundRate;
				wheel.fastBumpFactor = this.axles.frontAxle.fastBumpFactor;
				wheel.fastReboundFactor = this.axles.frontAxle.fastReboundFactor;
				wheel.pressure = this.axles.frontAxle.tiresPressure;
				wheel.optimalPressure = this.axles.frontAxle.optimalTiresPressure;
				wheel.SetTireStiffness();
				wheel.maxSteeringAngle = this.axles.frontAxle.maxSteeringAngle;
				wheel.axleWheelsLength = this.axles.frontAxle.wheels.Length;
				wheel.axlesNumber = this.axles.otherAxles.Length + 2;
				if (wheel.wheelPos == WheelPos.FRONT_RIGHT)
				{
					wheel.deltaCamber = -this.axles.frontAxle.deltaCamber;
					wheel.camber = -this.axles.frontAxle.camber;
				}
				else
				{
					wheel.deltaCamber = this.axles.frontAxle.deltaCamber;
					wheel.camber = this.axles.frontAxle.camber;
				}
			}
		}
		foreach (Wheel wheel2 in this.axles.rearAxle.wheels)
		{
			if (wheel2 != null)
			{
				wheel2.forwardGripFactor = this.axles.rearAxle.forwardGripFactor;
				wheel2.sidewaysGripFactor = this.axles.rearAxle.sidewaysGripFactor;
				wheel2.suspensionTravel = this.axles.rearAxle.suspensionTravel;
				wheel2.suspensionRate = this.axles.rearAxle.suspensionRate;
				wheel2.bumpRate = this.axles.rearAxle.bumpRate;
				wheel2.reboundRate = this.axles.rearAxle.reboundRate;
				wheel2.fastBumpFactor = this.axles.rearAxle.fastBumpFactor;
				wheel2.fastReboundFactor = this.axles.rearAxle.fastReboundFactor;
				wheel2.pressure = this.axles.rearAxle.tiresPressure;
				wheel2.optimalPressure = this.axles.rearAxle.optimalTiresPressure;
				wheel2.SetTireStiffness();
				wheel2.maxSteeringAngle = -this.axles.rearAxle.maxSteeringAngle;
				wheel2.axleWheelsLength = this.axles.rearAxle.wheels.Length;
				wheel2.axlesNumber = this.axles.otherAxles.Length + 2;
				if (wheel2.wheelPos == WheelPos.REAR_RIGHT)
				{
					wheel2.deltaCamber = -this.axles.rearAxle.deltaCamber;
					wheel2.camber = -this.axles.rearAxle.camber;
				}
				else
				{
					wheel2.deltaCamber = this.axles.rearAxle.deltaCamber;
					wheel2.camber = this.axles.rearAxle.camber;
				}
			}
		}
		foreach (Axle axle in this.axles.otherAxles)
		{
			foreach (Wheel wheel3 in axle.wheels)
			{
				if (wheel3 != null)
				{
					wheel3.forwardGripFactor = axle.forwardGripFactor;
					wheel3.sidewaysGripFactor = axle.sidewaysGripFactor;
					wheel3.suspensionTravel = axle.suspensionTravel;
					wheel3.suspensionRate = axle.suspensionRate;
					wheel3.bumpRate = axle.bumpRate;
					wheel3.reboundRate = axle.reboundRate;
					wheel3.fastBumpFactor = axle.fastBumpFactor;
					wheel3.fastReboundFactor = axle.fastReboundFactor;
					wheel3.pressure = axle.tiresPressure;
					wheel3.optimalPressure = axle.optimalTiresPressure;
					wheel3.SetTireStiffness();
					wheel3.maxSteeringAngle = axle.maxSteeringAngle;
					wheel3.axleWheelsLength = axle.wheels.Length;
					wheel3.axlesNumber = this.axles.otherAxles.Length + 2;
					if (wheel3 == axle.rightWheel)
					{
						wheel3.deltaCamber = -axle.deltaCamber;
						wheel3.camber = -axle.camber;
					}
					else
					{
						wheel3.deltaCamber = axle.deltaCamber;
						wheel3.camber = axle.camber;
					}
				}
			}
		}
	}

	public void SetTiresType()
	{
		foreach (Wheel w in this.axles.frontAxle.wheels)
		{
			this.LoadTiresData(w, this.axles.frontAxle.tires.ToString());
		}
		foreach (Wheel w2 in this.axles.rearAxle.wheels)
		{
			this.LoadTiresData(w2, this.axles.rearAxle.tires.ToString());
		}
		int num = 1;
		foreach (Axle axle in this.axles.otherAxles)
		{
			foreach (Wheel w3 in axle.wheels)
			{
				this.LoadTiresData(w3, axle.tires.ToString());
			}
			num++;
		}
	}

	public void LoadTiresData(Wheel w, string tires)
	{
		this.tiresFound = true;
		if (tires == "competition_front")
		{
			Array.Copy(TireParameters.aCompetitionFront, w.a, w.a.Length);
			Array.Copy(TireParameters.bCompetitionFront, w.b, w.b.Length);
			if (TireParameters.cCompetitionFront.Length != 0)
			{
				Array.Copy(TireParameters.cCompetitionFront, w.c, w.c.Length);
			}
		}
		else if (tires == "competition_rear")
		{
			Array.Copy(TireParameters.aCompetitionRear, w.a, w.a.Length);
			Array.Copy(TireParameters.bCompetitionRear, w.b, w.b.Length);
			if (TireParameters.cCompetitionRear.Length != 0)
			{
				Array.Copy(TireParameters.cCompetitionRear, w.c, w.c.Length);
			}
		}
		else if (tires == "supersport_front")
		{
			Array.Copy(TireParameters.aSuperSportFront, w.a, w.a.Length);
			Array.Copy(TireParameters.bSuperSportFront, w.b, w.b.Length);
			if (TireParameters.cSuperSportFront.Length != 0)
			{
				Array.Copy(TireParameters.cSuperSportFront, w.c, w.c.Length);
			}
		}
		else if (tires == "supersport_rear")
		{
			Array.Copy(TireParameters.aSuperSportRear, w.a, w.a.Length);
			Array.Copy(TireParameters.bSuperSportRear, w.b, w.b.Length);
			if (TireParameters.cSuperSportRear.Length != 0)
			{
				Array.Copy(TireParameters.cSuperSportRear, w.c, w.c.Length);
			}
		}
		else if (tires == "sport_front")
		{
			Array.Copy(TireParameters.aSportFront, w.a, w.a.Length);
			Array.Copy(TireParameters.bSportFront, w.b, w.b.Length);
			if (TireParameters.cSportFront.Length != 0)
			{
				Array.Copy(TireParameters.cSportFront, w.c, w.c.Length);
			}
		}
		else if (tires == "sport_rear")
		{
			Array.Copy(TireParameters.aSportRear, w.a, w.a.Length);
			Array.Copy(TireParameters.bSportRear, w.b, w.b.Length);
			if (TireParameters.cSportRear.Length != 0)
			{
				Array.Copy(TireParameters.cSportRear, w.c, w.c.Length);
			}
		}
		else if (tires == "touring_front")
		{
			Array.Copy(TireParameters.aTouringFront, w.a, w.a.Length);
			Array.Copy(TireParameters.bTouringFront, w.b, w.b.Length);
			if (TireParameters.cTouringFront.Length != 0)
			{
				Array.Copy(TireParameters.cTouringFront, w.c, w.c.Length);
			}
		}
		else if (tires == "touring_rear")
		{
			Array.Copy(TireParameters.aTouringRear, w.a, w.a.Length);
			Array.Copy(TireParameters.bTouringRear, w.b, w.b.Length);
			if (TireParameters.cTouringRear.Length != 0)
			{
				Array.Copy(TireParameters.cTouringRear, w.c, w.c.Length);
			}
		}
		else if (tires == "offroad_front")
		{
			Array.Copy(TireParameters.aOffRoadFront, w.a, w.a.Length);
			Array.Copy(TireParameters.bOffRoadFront, w.b, w.b.Length);
			if (TireParameters.cOffRoadFront.Length != 0)
			{
				Array.Copy(TireParameters.cOffRoadFront, w.c, w.c.Length);
			}
		}
		else if (tires == "offroad_rear")
		{
			Array.Copy(TireParameters.aOffRoadRear, w.a, w.a.Length);
			Array.Copy(TireParameters.bOffRoadRear, w.b, w.b.Length);
			if (TireParameters.cOffRoadRear.Length != 0)
			{
				Array.Copy(TireParameters.cOffRoadRear, w.c, w.c.Length);
			}
		}
		else if (tires == "truck_front")
		{
			Array.Copy(TireParameters.aTruckFront, w.a, w.a.Length);
			Array.Copy(TireParameters.bTruckFront, w.b, w.b.Length);
			if (TireParameters.cTruckFront.Length != 0)
			{
				Array.Copy(TireParameters.cTruckFront, w.c, w.c.Length);
			}
		}
		else if (tires == "truck_rear")
		{
			Array.Copy(TireParameters.aTruckRear, w.a, w.a.Length);
			Array.Copy(TireParameters.bTruckRear, w.b, w.b.Length);
			if (TireParameters.cTruckRear.Length != 0)
			{
				Array.Copy(TireParameters.cTruckRear, w.c, w.c.Length);
			}
		}
		else
		{
			this.tiresFound = false;
		}
		w.CalculateIdealSlipRatioIdealSlipAngle(20);
	}

	public void SetController(string strcontroller)
	{
		this.axisCarController = base.GetComponent<AxisCarController>();
		this.mouseCarcontroller = base.GetComponent<MouseCarController>();
		this.mobileCarController = base.GetComponent<MobileCarController>();
		if (strcontroller == CarDynamics.Controller.axis.ToString())
		{
			if (this.axisCarController == null)
			{
				this.axisCarController = base.transform.gameObject.AddComponent<AxisCarController>();
			}
			this.axisCarController.enabled = true;
			this.carController = this.axisCarController;
			if (this.drivetrain != null)
			{
				this.drivetrain.carController = this.axisCarController;
			}
			if (this.brakeLights != null)
			{
				this.brakeLights.carController = this.axisCarController;
			}
			if (this.dashBoard != null)
			{
				this.dashBoard.carController = this.axisCarController;
			}
			if (this.steeringWheel != null)
			{
				this.steeringWheel.carController = this.axisCarController;
			}
			if (this.soundController != null)
			{
				this.soundController.carController = this.axisCarController;
			}
			if (this.mouseCarcontroller != null)
			{
				this.mouseCarcontroller.enabled = false;
			}
			if (this.mobileCarController != null)
			{
				this.mobileCarController.enabled = false;
			}
			this.controller = CarDynamics.Controller.axis;
		}
		else if (strcontroller == CarDynamics.Controller.mouse.ToString())
		{
			if (this.mouseCarcontroller == null)
			{
				this.mouseCarcontroller = base.transform.gameObject.AddComponent<MouseCarController>();
			}
			this.mouseCarcontroller.enabled = true;
			this.mouseCarcontroller.smoothInput = false;
			this.carController = this.mouseCarcontroller;
			if (this.drivetrain != null)
			{
				this.drivetrain.carController = this.mouseCarcontroller;
			}
			if (this.brakeLights != null)
			{
				this.brakeLights.carController = this.mouseCarcontroller;
			}
			if (this.dashBoard != null)
			{
				this.dashBoard.carController = this.mouseCarcontroller;
			}
			if (this.steeringWheel != null)
			{
				this.steeringWheel.carController = this.mouseCarcontroller;
			}
			if (this.soundController != null)
			{
				this.soundController.carController = this.mouseCarcontroller;
			}
			if (this.axisCarController != null)
			{
				this.axisCarController.enabled = false;
			}
			if (this.mobileCarController != null)
			{
				this.mobileCarController.enabled = false;
			}
			this.controller = CarDynamics.Controller.mouse;
		}
		else if (strcontroller == CarDynamics.Controller.mobile.ToString())
		{
			if (this.mobileCarController == null)
			{
				this.mobileCarController = base.transform.gameObject.AddComponent<MobileCarController>();
			}
			this.mobileCarController.enabled = true;
			this.carController = this.mobileCarController;
			if (this.drivetrain != null)
			{
				this.drivetrain.carController = this.mobileCarController;
			}
			if (this.brakeLights != null)
			{
				this.brakeLights.carController = this.mobileCarController;
			}
			if (this.dashBoard != null)
			{
				this.dashBoard.carController = this.mobileCarController;
			}
			if (this.steeringWheel != null)
			{
				this.steeringWheel.carController = this.mobileCarController;
			}
			if (this.soundController != null)
			{
				this.soundController.carController = this.mobileCarController;
			}
			if (this.axisCarController != null)
			{
				this.axisCarController.enabled = false;
			}
			if (this.mouseCarcontroller != null)
			{
				this.mouseCarcontroller.enabled = false;
			}
			this.controller = CarDynamics.Controller.mobile;
		}
		else if (strcontroller == CarDynamics.Controller.external.ToString())
		{
			if (this.mouseCarcontroller != null)
			{
				this.mouseCarcontroller.throttle = (this.drivetrain.throttle = 0f);
				this.mouseCarcontroller.enabled = false;
			}
			if (this.axisCarController != null)
			{
				this.axisCarController.throttle = (this.drivetrain.throttle = 0f);
				this.axisCarController.enabled = false;
			}
			if (this.mobileCarController != null)
			{
				this.mobileCarController.throttle = (this.drivetrain.throttle = 0f);
				this.mobileCarController.enabled = false;
			}
			this.controller = CarDynamics.Controller.external;
		}
	}

	private void FixedUpdate()
	{
		this.body.centerOfMass = this.centerOfMass.localPosition;
		this.fixedTimeStepScalar = 0.02f / Time.fixedDeltaTime;
		this.invFixedTimeStepScalar = 1f / this.fixedTimeStepScalar;
		this.velo = Mathf.Abs(this.myTransform.InverseTransformDirection(this.body.velocity).z);
		if (Application.isEditor)
		{
			this.SetBrakes();
			this.SetController(this.controller.ToString());
			this.axles.frontAxle.deltaCamber = this.axles.frontAxle.camber - this.axles.frontAxle.oldCamber;
			if (this.axles.frontAxle.deltaCamber != 0f)
			{
				this.axles.frontAxle.oldCamber = this.axles.frontAxle.camber;
				this.SetWheelsParams();
			}
			this.axles.rearAxle.deltaCamber = this.axles.rearAxle.camber - this.axles.rearAxle.oldCamber;
			if (this.axles.frontAxle.deltaCamber != 0f)
			{
				this.axles.rearAxle.oldCamber = this.axles.rearAxle.camber;
				this.SetWheelsParams();
			}
			foreach (Axle axle in this.axles.otherAxles)
			{
				axle.deltaCamber = axle.camber - axle.oldCamber;
				if (axle.deltaCamber != 0f)
				{
					axle.oldCamber = axle.camber;
					this.SetWheelsParams();
				}
			}
		}
		if (this.axles.frontAxle.leftWheel != null && this.axles.frontAxle.rightWheel != null)
		{
			this.antiRollBarForce = (this.axles.frontAxle.leftWheel.compression - this.axles.frontAxle.rightWheel.compression) * this.axles.frontAxle.antiRollBarRate;
			this.axles.frontAxle.leftWheel.antiRollBarForce = this.antiRollBarForce;
			this.axles.frontAxle.rightWheel.antiRollBarForce = -this.antiRollBarForce;
		}
		if (this.axles.rearAxle.leftWheel != null && this.axles.rearAxle.rightWheel != null)
		{
			this.antiRollBarForce = (this.axles.rearAxle.leftWheel.compression - this.axles.rearAxle.rightWheel.compression) * this.axles.rearAxle.antiRollBarRate;
			this.axles.rearAxle.leftWheel.antiRollBarForce = this.antiRollBarForce;
			this.axles.rearAxle.rightWheel.antiRollBarForce = -this.antiRollBarForce;
		}
		foreach (Axle axle2 in this.axles.otherAxles)
		{
			if (axle2.leftWheel != null && axle2.rightWheel != null)
			{
				this.antiRollBarForce = (axle2.leftWheel.compression - axle2.rightWheel.compression) * axle2.antiRollBarRate;
				axle2.leftWheel.antiRollBarForce = this.antiRollBarForce;
				axle2.rightWheel.antiRollBarForce = -this.antiRollBarForce;
			}
		}
		this.normalForceF = (this.normalForceR = 0f);
		foreach (Wheel wheel in this.axles.frontAxle.wheels)
		{
			this.normalForceF += wheel.normalForce;
		}
		if (this.axles.frontAxle.wheels.Length != 0)
		{
			this.normalForceF /= (float)this.axles.frontAxle.wheels.Length;
		}
		foreach (Wheel wheel2 in this.axles.rearAxle.wheels)
		{
			this.normalForceR += wheel2.normalForce;
		}
		if (this.axles.rearAxle.wheels.Length != 0)
		{
			this.normalForceR /= (float)this.axles.rearAxle.wheels.Length;
		}
		if (this.normalForceF + this.normalForceR != 0f)
		{
			this.frontRearWeightRepartition = this.RoundTo(this.normalForceF / (this.normalForceF + this.normalForceR), 2);
		}
		float num = this.body.mass * -Physics.gravity.y * 0.25f;
		if (this.zlocalPosition > 0f)
		{
			this.frontnforce = num * (1f + this.zlocalPosition);
			this.backnforce = num * (1f - this.zlocalPosition);
		}
		else
		{
			this.frontnforce = num * (1f + this.zlocalPosition);
			this.backnforce = num * (1f - this.zlocalPosition);
		}
		if (this.normalForceR != 0f)
		{
			this.factor1 = this.normalForceF / this.normalForceR;
		}
		if (this.backnforce != 0f)
		{
			this.factor2 = this.frontnforce / this.backnforce;
		}
		this.factor3 = this.factor2 + 0.25f * (1f - this.factor2);
		if (this.factor1 < this.factor3)
		{
			this.deltaFactor = this.factor3 - this.factor1;
		}
		else
		{
			this.deltaFactor = this.factor1 - this.factor3;
		}
		this.factor = this.factor3 - this.deltaFactor;
		this.factor = Mathf.Clamp(this.factor, 0.25f, 1f);
		this.forceFeedback = 0f;
		if (this.enableForceFeedback)
		{
			float num2 = 0f;
			foreach (Wheel wheel3 in this.axles.allWheels)
			{
				if (wheel3.maxSteeringAngle != 0f)
				{
					this.forceFeedback += wheel3.Mz;
					num2 += 1f;
				}
			}
			this.forceFeedback /= num2;
		}
	}

	public float SlipVelo()
	{
		float num = 0f;
		foreach (Wheel wheel in this.axles.allWheels)
		{
			num += wheel.slipVelo;
		}
		return num * this.invAllWheelsLength;
	}

	public bool AllWheelsOnGround()
	{
		bool flag = false;
		foreach (Wheel wheel in this.axles.allWheels)
		{
			flag = wheel.onGroundDown;
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	private float frontnforce;

	private float backnforce;

	private float factor1;

	private float factor2;

	private float factor3;

	private float deltaFactor;

	[HideInInspector]
	public float factor;

	[HideInInspector]
	public float velo;

	public CarDynamics.Controller controller;

	[HideInInspector]
	public CarController carController;

	private AxisCarController axisCarController;

	private MouseCarController mouseCarcontroller;

	private MobileCarController mobileCarController;

	private Drivetrain drivetrain;

	private BrakeLights brakeLights;

	private DashBoard dashBoard;

	private SteeringWheel steeringWheel;

	private SoundController soundController;

	private Axles axles;

	[HideInInspector]
	public float transitionDamperVelo = 0.3f;

	public Transform centerOfMass;

	private GameObject centerOfMassObject;

	private Vector3 deltaCenterOfMass;

	private Vector3 originalCenterOfMass;

	private Transform myTransform;

	public float dampAbsRoadVelo = 8f;

	public float inertiaFactor = 1f;

	public float frontRearWeightRepartition = 0.5f;

	public float frontRearBrakeBalance = 0.65f;

	public float frontRearHandBrakeBalance;

	public bool enableForceFeedback;

	[HideInInspector]
	public float forceFeedback;

	[HideInInspector]
	public bool tridimensionalTire;

	[HideInInspector]
	public float airDensity = 1.2041f;

	public Skidmarks skidmarks;

	[HideInInspector]
	public float xlocalPosition;

	[HideInInspector]
	public float xlocalPosition_orig;

	[HideInInspector]
	public float zlocalPosition;

	[HideInInspector]
	public float zlocalPosition_orig;

	[HideInInspector]
	public float ylocalPosition;

	[HideInInspector]
	public float ylocalPosition_orig;

	private float normalForceR;

	private float normalForceF;

	private float antiRollBarForce;

	[HideInInspector]
	public float fixedTimeStepScalar;

	[HideInInspector]
	public float invFixedTimeStepScalar;

	private float invAllWheelsLength;

	private Rigidbody body;

	private bool tiresFound;

	public enum Controller
	{
		axis,
		mouse,
		mobile,
		external
	}

	public enum Tires
	{
		competition_front,
		competition_rear,
		supersport_front,
		supersport_rear,
		sport_front,
		sport_rear,
		touring_front,
		touring_rear,
		offroad_front,
		offroad_rear,
		truck_front,
		truck_rear
	}
}
