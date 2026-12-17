using System;
using UnityEngine;

public class Wheel : MonoBehaviour
{
	private float PseudoAtan(float x)
	{
		float num = Mathf.Abs(x);
		return x * (1f + 1.1f * num) / (1f + 2f * (1.6f * num + 1.1f * x * x) / 3.14159274f);
	}

	private float CalcLongitudinalForce(float Fz, float slipRatio)
	{
		slipRatio *= 100f;
		float num = Fz * Fz;
		float num2 = this.b[0];
		float num3 = this.maxFy = (this.b[1] * num + this.b[2] * Fz) * this.m_gripMaterial * this.forwardGripFactor;
		float num4 = (this.b[3] * num + this.b[4] * Fz) * Mathf.Exp(-this.b[5] * Fz);
		this.relaxLong = 0f;
		if (this.pressure != 0f && this.tirePressureEnabled && this.longitudinalTireStiffness > 0f)
		{
			this.relaxLong = num4 / this.longitudinalTireStiffness;
		}
		float num5 = num4 / (num2 * num3);
		float num6 = this.b[6] * num + this.b[7] * Fz + this.b[8];
		float num7 = 0f;
		float num8 = slipRatio + num7;
		float num9 = num5 * num8;
		return num3 * Mathf.Sin(num2 * this.PseudoAtan(num9 - num6 * (num9 - this.PseudoAtan(num9))));
	}

	private float CalcLateralForce(float Fz, float slipAngle, float inclination)
	{
		float num = Fz * Fz;
		float num2 = this.a[0];
		float num3 = this.maxFx = (this.a[1] * num + this.a[2] * Fz) * this.m_gripMaterial * this.sidewaysGripFactor;
		float num4 = this.a[3] * Mathf.Sin(2f * this.PseudoAtan(Fz / this.a[4])) * (1f - this.a[5] * Mathf.Abs(inclination));
		this.relaxLat = 0f;
		if (this.pressure != 0f && this.tirePressureEnabled && this.lateralTireStiffness > 0f)
		{
			this.relaxLat = num4 / this.lateralTireStiffness;
		}
		float num5 = num4 / (num2 * num3);
		float num6 = this.a[6] * Fz + this.a[7];
		float num7 = 0f;
		float num8 = -this.a[11] * Fz * Mathf.Abs(inclination * Mathf.Clamp(this.absRoadVelo * 100f, 0f, 1f)) + this.a[12] * Fz + this.a[13];
		float num9 = slipAngle + num7;
		float num10 = num5 * num9;
		return num3 * Mathf.Sin(num2 * this.PseudoAtan(num10 - num6 * (num10 - this.PseudoAtan(num10)))) + num8;
	}

	private float CalcAligningForce(float Fz, float slipAngle, float inclination)
	{
		float num = Fz * Fz;
		float num2 = this.c[0];
		float num3 = this.maxMz = (this.c[1] * num + this.c[2] * Fz) * this.m_gripMaterial * this.sidewaysGripFactor;
		float num4 = (this.c[3] * num + this.c[4] * Fz) * (1f - this.c[6] * Mathf.Abs(inclination)) * Mathf.Exp(-this.c[5] * Fz);
		float num5 = num4 / (num2 * num3);
		float num6 = (this.c[7] * num + this.c[8] * Fz + this.c[9]) * (1f - this.c[10] * Mathf.Abs(inclination));
		float num7 = 0f;
		float num8 = (this.c[14] * num + this.c[15] * Fz) * inclination + this.c[16] * Fz + this.c[17];
		float num9 = slipAngle + num7;
		float num10 = num5 * num9;
		return num3 * Mathf.Sin(num2 * this.PseudoAtan(num10 + num6 * (this.PseudoAtan(num10) - num10))) + num8;
	}

	private Vector3 CalcForces(float Fz)
	{
		Fz *= 0.001f;
		float num = 1f;
		float num2 = 20f;
		if (Fz > num2)
		{
			num = Mathf.Clamp(Fz / num2, 1f, 2f);
			Fz = num2;
		}
		if (this.slipRatio_hat != null && this.slipAngle_hat != null)
		{
			this.LookupIdealSlipRatioIdealSlipAngle(Fz);
		}
		this.wheelTireVelo = this.angularVelocity * this.radiusLoaded;
		this.absRoadVelo = Mathf.Abs(this.wheelRoadVelo);
		this.B_ = this.relaxLong * 100f;
		this.b_ = this.relaxLat * 100f;
		if (this.B_ < 0.35f * this.cardynamics.invFixedTimeStepScalar)
		{
			this.B_ = 0.35f * this.cardynamics.invFixedTimeStepScalar;
		}
		if (this.b_ < 0.5f * this.cardynamics.invFixedTimeStepScalar)
		{
			this.b_ = 0.5f * this.cardynamics.invFixedTimeStepScalar;
		}
		float num3 = this.velo * 0.02f;
		if (num3 < 1f)
		{
			num3 = 1f;
		}
		this.B_ *= num3;
		this.b_ *= num3;
		float num4 = Mathf.Max(this.absRoadVelo, this.dampAbsRoadVelo);
		this.deltaRatio1 = this.wheelTireVelo - this.wheelRoadVelo - num4 * this.differentialSlipRatio;
		this.deltaRatio1 /= this.B_;
		this.differentialSlipRatio += this.deltaRatio1 * Time.deltaTime;
		this.slipRatio = this.differentialSlipRatio;
		this.slipRatio = Mathf.Clamp(this.slipRatio, -1.5f, 1.5f);
		float num5 = 1f;
		float num6 = Mathf.Abs(this.slipAngle);
		float num7 = this.idealSlipAngle * 0.5f;
		if (num6 < num7 && (this.wheelPos == WheelPos.REAR_RIGHT || this.wheelPos == WheelPos.REAR_LEFT))
		{
			num5 = (num6 - this.cardynamics.factor * num6 + num7 * this.cardynamics.factor) / num7;
		}
		this.deltaAngle1 = this.wheelRoadVeloLat - num4 * this.tanSlipAngle;
		this.deltaAngle1 /= this.b_;
		this.tanSlipAngle += this.deltaAngle1 * Time.deltaTime;
		this.slipAngle = -this.PseudoAtan(this.tanSlipAngle) * 57.29578f / num5;
		this.slipAngle = Mathf.Clamp(this.slipAngle, -90f, 90f);
		this.longitudinalSlip = this.slipRatio / this.idealSlipRatio;
		this.lateralSlip = this.slipAngle / this.idealSlipAngle;
		this.m_gripMaterial = (this.gripMaterial + this.gripSlip + this.gripVelo) * this.gripPressure * num;
		float num8 = Mathf.Max(Mathf.Sqrt(this.longitudinalSlip * this.longitudinalSlip + this.lateralSlip * this.lateralSlip), 0.0001f);
		this.Fx = this.longitudinalSlip / num8 * this.CalcLongitudinalForce(Fz, num8 * this.idealSlipRatio);
		this.Fy = this.lateralSlip / num8 * this.CalcLateralForce(Fz, num8 * this.idealSlipAngle, this.inclination);
		if (this.cardynamics.enableForceFeedback && this.maxSteeringAngle != 0f)
		{
			this.Mz = this.CalcAligningForce(Fz, this.slipAngle, this.inclination);
		}
		else
		{
			this.Mz = 0f;
		}
		if (float.IsInfinity(this.Fx) || float.IsNaN(this.Fx))
		{
			this.Fx = 0f;
		}
		if (float.IsInfinity(this.Fy) || float.IsNaN(this.Fy))
		{
			this.Fy = 0f;
		}
		return new Vector3(this.Fx, this.Fy, this.Mz);
	}

	private void LookupIdealSlipRatioIdealSlipAngle(float load)
	{
		int length = this.slipRatio_hat.GetLength(0);
		float num = 0.5f;
		if (load < num)
		{
			this.idealSlipRatio = this.slipRatio_hat[0];
			this.idealSlipAngle = this.slipAngle_hat[0];
		}
		else if (load >= num * (float)length)
		{
			this.idealSlipRatio = this.slipRatio_hat[length - 1];
			this.idealSlipAngle = this.slipAngle_hat[length - 1];
		}
		else
		{
			int num2 = (int)(load / num);
			num2--;
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 >= this.slipRatio_hat.GetLength(0))
			{
				num2 = this.slipRatio_hat.GetLength(0) - 1;
			}
			float num3 = (load - num * (float)(num2 + 1)) / num;
			this.idealSlipRatio = this.slipRatio_hat[num2] * (1f - num3) + this.slipRatio_hat[num2 + 1] * num3;
			this.idealSlipAngle = this.slipAngle_hat[num2] * (1f - num3) + this.slipAngle_hat[num2 + 1] * num3;
		}
	}

	public void CalculateIdealSlipRatioIdealSlipAngle(int tablesize)
	{
		float num = 0.5f;
		Array.Resize<float>(ref this.slipRatio_hat, tablesize);
		Array.Resize<float>(ref this.slipAngle_hat, tablesize);
		for (int i = 0; i < tablesize; i++)
		{
			this.FindIdealSlipRatioIdealSlipAngle((float)(i + 1) * num, i, 400);
		}
	}

	private void FindIdealSlipRatioIdealSlipAngle(float load, int i, int iterations)
	{
		float num = 0f;
		for (float num2 = -2f; num2 < 2f; num2 += 4f / (float)iterations)
		{
			float num3 = this.CalcLongitudinalForce(load, num2);
			if (num3 > num)
			{
				this.slipRatio_hat[i] = num2;
				num = num3;
			}
		}
		num = 0f;
		for (float num2 = -20f; num2 < 20f; num2 += 40f / (float)iterations)
		{
			float num3 = this.CalcLateralForce(load, num2, 0f);
			if (num3 > num)
			{
				this.slipAngle_hat[i] = num2;
				num = num3;
			}
		}
	}

	private void Awake()
	{
		this.m_gripMaterial = this.gripMaterial;
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "garage" || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "garage")
		{
			this.mass = 6000f;
		}
	}

	private void Start()
	{
		this.myTransform = base.transform;
		this.trs = this.myTransform.parent;
		while (this.trs != null && this.trs.GetComponent<Rigidbody>() == null)
		{
			this.trs = this.trs.parent;
		}
		if (this.trs != null)
		{
			this.body = this.trs.GetComponent<Rigidbody>();
		}
		this.trs = this.myTransform.parent;
		while (this.trs.GetComponent<PhysicMaterials>() == null)
		{
			if (!this.trs.parent)
			{
				break;
			}
			this.trs = this.trs.parent;
		}
		this.physicMaterials = this.trs.GetComponent<PhysicMaterials>();
		this.trs = this.myTransform.parent;
		while (this.trs.GetComponent<CarDynamics>() == null)
		{
			this.trs = this.trs.parent;
		}
		this.cardynamics = this.trs.GetComponent<CarDynamics>();
		this.drivetrain = this.trs.GetComponent<Drivetrain>();
		this.axles = this.trs.GetComponent<Axles>();
		this.localScale = 1f / (this.trs.localScale.y * this.myTransform.localScale.y);
		this.layerMask = (1 << this.trs.gameObject.layer | 1 << this.myTransform.gameObject.layer | 134217728);
		this.layerMask = ~this.layerMask;
		this.radiusLoaded = this.radius;
		if (this.rimRadius == 0f)
		{
			this.rimRadius = this.radius * 0.735f;
		}
		this.sidewallHeight = this.radius - this.rimRadius;
		if (this.mass < 50f * this.cardynamics.invFixedTimeStepScalar)
		{
			this.mass = 50f * this.cardynamics.invFixedTimeStepScalar;
		}
		if (this.rotationalInertia == 0f || this.rotationalInertia < this.mass / 4f * this.radius * this.radius)
		{
			this.rotationalInertia = this.mass / 4f * this.radius * this.radius;
		}
		this.originalMass = this.mass;
		if (this.onDyno)
		{
			this.model = base.transform.Find("dyno_support").gameObject;
		}
		if (this.model == null)
		{
			this.model = new GameObject("temp_model");
			this.model.transform.parent = base.transform;
			this.model.transform.localPosition = new Vector3(0f, 0f, 0f);
			this.model.transform.localRotation = Quaternion.identity;
			UnityEngine.Debug.LogWarning(string.Concat(new object[]
			{
				"UnityCar: wheel model in ",
				this.wheelPos,
				" is missing. Using empty object (",
				this.trs.name,
				")"
			}));
		}
		this.modelTransform = this.model.transform;
		if (this.caliperModel != null)
		{
			this.caliperModelTransform = this.caliperModel.transform;
		}
		this.skidmarks = this.cardynamics.skidmarks;
		if (this.skidmarks)
		{
			this.skidSmoke = (this.skidmarks.GetComponentInChildren(typeof(ParticleEmitter)) as ParticleEmitter);
		}
		this.suspensionLineRenderer = base.gameObject.GetComponent<LineRenderer>();
		if (this.suspensionLineRenderer == null)
		{
			this.suspensionLineRenderer = base.gameObject.AddComponent<LineRenderer>();
		}
		this.suspensionLineRenderer.material = new Material(Shader.Find("Diffuse"));
		this.suspensionLineRenderer.material.color = Color.yellow;
		this.suspensionLineRenderer.SetWidth(0.01f, 0.1f);
		this.suspensionLineRenderer.useWorldSpace = false;
		this.suspensionLineRenderer.castShadows = false;
		this.camber *= 1f;
		if (this.camber == 0f)
		{
			this.up = this.myTransform.up;
		}
		else
		{
			this.camberRotation = Quaternion.AngleAxis(-this.camber, this.forwardNormal);
			this.up = this.camberRotation * this.myTransform.up;
		}
		this.SetTireStiffness();
	}

	public void SetTireStiffness()
	{
		this.sidewallHeight = this.radius - this.rimRadius;
		this.verticalTireStiffness = this.radius / this.rimRadius * 0.25f * this.width * this.pressure * 1000f / this.sidewallHeight;
		this.radialDampingRatio = 0.6f;
		this.criticalDamping = 2f * Mathf.Sqrt(this.mass * this.verticalTireStiffness);
		this.tireDampingRate = this.criticalDamping * this.radialDampingRatio;
		if (this.pressure == 0f)
		{
			this.lateralTireStiffness = 0f;
		}
		else
		{
			this.lateralTireStiffness = 4f * this.width * (this.pressure + 0.24f * this.optimalPressure) * (1f - this.sidewallHeight / this.radius * (this.radius / this.width)) * 1000f;
		}
		if (this.lateralTireStiffness != 0f && this.lateralTireStiffness < 20000f)
		{
			this.lateralTireStiffness = 20000f;
		}
		this.longitudinalTireStiffness = 4f * this.lateralTireStiffness;
	}

	private Vector3 RoadForce(float normalForce, Vector3 groundNormal)
	{
		this.isSkidSmoke = true;
		if (this.physicMaterials)
		{
			this.physicMaterial = this.hitDown.collider.sharedMaterial;
			if (this.physicMaterial == this.physicMaterials.track || this.physicMaterial == null)
			{
				this.isSkidSmoke = true;
				this.gripMaterial = this.physicMaterials.trackGrip;
				this.rollingFrictionCoefficient = this.physicMaterials.trackRollingFriction;
				this.staticFrictionCoefficient = this.physicMaterials.trackStaticFriction;
			}
			else if (this.physicMaterial == this.physicMaterials.grass)
			{
				this.isSkidSmoke = false;
				this.gripMaterial = this.physicMaterials.grassGrip;
				this.rollingFrictionCoefficient = this.physicMaterials.grassRollingFriction;
				this.staticFrictionCoefficient = this.physicMaterials.grassStaticFriction;
			}
			else if (this.physicMaterial == this.physicMaterials.sand)
			{
				this.isSkidSmoke = false;
				this.gripMaterial = this.physicMaterials.sandGrip;
				this.rollingFrictionCoefficient = this.physicMaterials.sandRollingFriction;
				this.staticFrictionCoefficient = this.physicMaterials.sandStaticFriction;
			}
			else if (this.physicMaterial == this.physicMaterials.offRoad)
			{
				this.isSkidSmoke = false;
				this.gripMaterial = this.physicMaterials.offRoadGrip;
				this.rollingFrictionCoefficient = this.physicMaterials.offRoadRollingFriction;
				this.staticFrictionCoefficient = this.physicMaterials.offRoadStaticFriction;
			}
			else if (this.physicMaterial == this.physicMaterials.DirtTrack)
			{
				this.isSkidSmoke = false;
				this.gripMaterial = this.physicMaterials.dirtTrackGrip;
				this.rollingFrictionCoefficient = this.physicMaterials.dirtTrackRollingFriction;
				this.staticFrictionCoefficient = this.physicMaterials.dirtTrackStaticFriction;
			}
		}
		float y = this.maxSteeringAngle * this.steering;
		this.localRotation = Quaternion.Euler(0f, y, 0f);
		this.right = this.myTransform.TransformDirection(this.localRotation * Vector3.right);
		this.inclination_sin = Vector3.Dot(this.right, groundNormal);
		this.rightNormal = this.right - groundNormal * this.inclination_sin;
		this.forwardNormal = Vector3.Cross(this.rightNormal, groundNormal);
		this.inclination_rad = Mathf.Asin(this.inclination_sin);
		this.inclination = -(this.inclination_rad * 57.29578f + this.camber);
		this.inclination = Mathf.Clamp(this.inclination, -15f, 15f);
		this.wheelRoadVelo = Vector3.Dot(this.wheelVelo, this.forwardNormal);
		this.wheelRoadVeloLat = Vector3.Dot(this.wheelVelo, this.rightNormal);
		Vector3 vector = this.CalcForces(normalForce);
		this.longForce = this.forwardNormal * vector.x;
		this.latForce = this.rightNormal * vector.y;
		this.totalForce = this.longForce + this.latForce;
		this.roadTorqueImpulse = vector.x * this.radiusLoaded * Time.deltaTime;
		this.wheelImpulse = 0f;
		if (this.drivetrain != null && this.drivetrain.clutch != null && this.drivetrain.ratio != 0f && this.drivetrain.clutch.GetClutchPosition() != 0f)
		{
			this.wheelImpulse = this.CalcWheelImpulse(this.totalFrictionTorqueImpulse, this.roadTorqueImpulse, this.totalRotationalInertia, this.angularVelocity);
		}
		return this.totalForce;
	}

	private float CalcWheelImpulse(float totalFrictionTorqueImpulse, float roadTorqueImpulse, float totalRotationalInertia, float angularVelocity)
	{
		float num = Mathf.Clamp(angularVelocity * totalRotationalInertia, -totalFrictionTorqueImpulse, totalFrictionTorqueImpulse);
		return -(num + roadTorqueImpulse);
	}

	private void CalcWheelMovement()
	{
		if (this.model != null)
		{
			this.rotation += this.angularVelocity * Time.deltaTime;
			if (float.IsInfinity(this.rotation) || float.IsNaN(this.rotation))
			{
				this.rotation = 0f;
			}
			this.modelTransform.localPosition = Vector3.up * (this.compression - this.suspensionTravel) * this.localScale;
			this.modelTransform.localRotation = Quaternion.Euler(57.29578f * this.rotation, this.maxSteeringAngle * this.steering, 0f);
			this.myTransform.localEulerAngles = new Vector3(this.myTransform.localEulerAngles.x, this.myTransform.localEulerAngles.y, this.camber);
			if (this.caliperModel != null)
			{
				this.caliperModelTransform.localPosition = this.modelTransform.localPosition;
				this.caliperModelTransform.localRotation = Quaternion.Euler(0f, this.maxSteeringAngle * this.steering, 0f);
			}
		}
	}

	private void Update()
	{
		if (this.skidSmoke)
		{
			this.CalcSkidSmoke();
		}
		this.CalcWheelMovement();
	}

	private void FixedUpdate()
	{
		this.velo = this.cardynamics.velo * 3.6f;
		this.pos = this.myTransform.position;
		if (this.camber == 0f)
		{
			this.up = this.myTransform.up;
		}
		else if (this.deltaCamber != 0f)
		{
			this.camberRotation = Quaternion.AngleAxis(-this.camber, this.forwardNormal);
			this.up = this.camberRotation * this.myTransform.up;
		}
		this.modelPosition = this.modelTransform.position;
		this.wheelVelo = this.body.GetPointVelocity(this.pos);
		this.dampAbsRoadVelo = this.cardynamics.dampAbsRoadVelo;
		this.oldNormalVelocity = this.normalVelocity;
		this.rollingResistanceTorque = this.normalForce * this.rollingFrictionCoefficient * this.radiusLoaded;
		this.totalRotationalInertia = this.rotationalInertia + this.drivetrainInertia;
		this.totalFrictionTorque = this.brakeFrictionTorque * 2f * this.brake + this.handbrakeFrictionTorque * 2f * this.handbrake + this.rollingResistanceTorque + this.wheelFrictionTorque;
		this.totalFrictionTorqueImpulse = this.totalFrictionTorque * Time.deltaTime;
		this.frictionAngularDelta = this.totalFrictionTorqueImpulse / this.totalRotationalInertia;
		this.onGroundDown = Physics.Raycast(this.pos, -this.up, out this.hitDown, this.suspensionTravel + this.radiusLoaded, this.layerMask);
		if (this.onGroundDown)
		{
			this.cos = Vector3.Dot(this.hitDown.normal, this.up);
			this.groundNormal = this.hitDown.normal;
			float num = 0f;
			this.roadDistance = this.hitDown.distance + num;
			if (this.cos >= 0.99f)
			{
				this.normalVelocity = -Vector3.Dot(this.wheelVelo, this.groundNormal) * this.cos;
			}
			else
			{
				this.normalVelocity = -Vector3.Dot(this.wheelVelo, this.up);
			}
			this.deltaVelocity = this.normalVelocity - this.oldNormalVelocity;
			this.accel = this.deltaVelocity / Time.deltaTime;
			this.nextVelocity = this.normalVelocity + this.accel * Time.deltaTime;
			this.gripPressure = 1f;
			this.pressureFactor = 1f;
			if (this.tirePuncture)
			{
				this.rimScraping = true;
				this.radiusLoaded = this.radius - this.sidewallHeight;
				this.gripPressure = 0.1f;
			}
			else
			{
				this.rimScraping = false;
				if (this.pressure != 0f && this.tirePressureEnabled)
				{
					this.pressureFactor = this.pressure / this.optimalPressure;
					if (this.pressureFactor < 0.5f)
					{
						this.pressureFactor = 0.5f;
					}
					this.gripPressure = Mathf.Sqrt(this.pressureFactor);
					if (this.gripPressure > 1f)
					{
						this.gripPressure = 1f;
					}
				}
			}
			if (this.pressure == 0f || this.tirePuncture || !this.tirePressureEnabled)
			{
				this.springLength = this.roadDistance - this.radiusLoaded;
			}
			this.compression = this.suspensionTravel - this.springLength;
			this.nextCompression = this.compression + this.nextVelocity * Time.deltaTime;
			this.overTravel = this.compression - this.suspensionTravel;
			this.compression = Mathf.Clamp(this.compression, 0f, this.suspensionTravel);
			if (this.pressure != 0f && this.tirePressureEnabled && !this.tirePuncture)
			{
				this.tireForce = this.TireForce();
			}
			else
			{
				this.tireDeflection = 0f;
				this.deflectionVelocity = 0f;
				this.tireForce = 0f;
				this.radiusLoaded = this.radius;
				this.verticalTireStiffness = (this.lateralTireStiffness = (this.longitudinalTireStiffness = 0f));
			}
			this.suspensionForce = this.SuspensionForce(this.compression);
			this.bumpStopForce = 0f;
			if (this.overTravel >= 0f || this.nextCompression >= this.suspensionTravel)
			{
				this.bumpStopForce = this.BumpStopForce(this.overTravel) - this.suspensionForce;
				if (this.bumpStopForce < 0f)
				{
					this.bumpStopForce = 0f;
				}
				if (!this.onDyno)
				{
					this.body.AddForceAtPosition(this.bumpStopForce * this.up, this.pos);
				}
			}
			this.normalForce = this.suspensionForce + this.bumpStopForce;
			if (this.suspensionLineRenderer != null)
			{
				if (this.showForces)
				{
					this.suspensionLineRenderer.enabled = true;
					this.suspensionLineRenderer.SetPosition(1, new Vector3(0f, 0.0005f * this.suspensionForce, 0f));
				}
				else
				{
					this.suspensionLineRenderer.enabled = false;
				}
			}
			this.roadForce = this.RoadForce(this.normalForce, this.groundNormal);
			this.oldAngularVelocity = this.angularVelocity;
			this.angularVelocity += (this.lockingTorqueImpulse - this.roadTorqueImpulse) / this.totalRotationalInertia;
			if (Mathf.Abs(this.angularVelocity) > this.frictionAngularDelta)
			{
				this.angularVelocity -= this.frictionAngularDelta * Mathf.Sign(this.angularVelocity);
			}
			else
			{
				this.angularVelocity = 0f;
			}
			float num2 = this.angularVelocity - this.oldAngularVelocity;
			float num3 = num2 * 0.85f * Mathf.Clamp01(this.cardynamics.invFixedTimeStepScalar);
			this.angularVelocity -= num3;
			this.lateralTireDeflection = 0f;
			if (this.pressure != 0f && this.tirePressureEnabled && this.lateralTireStiffness != 0f)
			{
				this.lateralTireDeflection = this.Fy / this.lateralTireStiffness;
				if (Mathf.Abs(this.lateralTireDeflection) <= 0.0001f)
				{
					this.lateralTireDeflection = 0f;
				}
				this.overTurningMoment = 0f;
				if (this.lateralTireDeflection != 0f)
				{
					this.overTurningMoment = -this.normalForce * this.lateralTireDeflection;
					this.body.AddTorque(this.myTransform.forward * this.overTurningMoment);
					this.Mz += this.Fx * this.lateralTireDeflection;
				}
			}
			if (!this.onDyno)
			{
				this.body.AddForceAtPosition(this.roadForce + this.suspensionForce * this.groundNormal, this.modelPosition);
			}
			float sqrMagnitude = this.body.velocity.sqrMagnitude;
			if (sqrMagnitude <= 4f)
			{
				float num4 = this.CalculateFractionalMass() * -Physics.gravity.y;
				Vector3 vector = Vector3.Cross(this.myTransform.forward, this.groundNormal);
				Vector3 vector2 = this.rightNormal;
				if (sqrMagnitude < 1f && (this.brake != 0f || this.handbrake != 0f))
				{
					vector2 = this.right * (1f - Mathf.Max(this.brake, this.handbrake)) - vector * Mathf.Max(this.brake, this.handbrake);
				}
				float num5 = Vector3.Dot(-vector2, Vector3.up);
				float num6 = num4 * num5 * this.cos;
				float num7 = this.staticFrictionCoefficient * this.m_gripMaterial * this.sidewaysGripFactor * num4;
				float d = num6;
				if (num7 < Mathf.Abs(num6))
				{
					d = num7 * Mathf.Sign(num6);
				}
				if (!this.onDyno)
				{
					this.body.AddForceAtPosition(d * -vector2, this.modelPosition);
				}
				if (sqrMagnitude < 1f && (this.brake != 0f || this.handbrake != 0f))
				{
					Vector3 lhs = Vector3.Cross(this.myTransform.right, this.groundNormal);
					float num8 = Vector3.Dot(lhs, Vector3.up);
					float num9 = 1f;
					float num10;
					if (this.wheelPos == WheelPos.FRONT_LEFT || this.wheelPos == WheelPos.FRONT_RIGHT)
					{
						if (this.cardynamics.frontRearBrakeBalance >= 0.9f || this.cardynamics.frontRearBrakeBalance <= 0.1f)
						{
							num9 = this.cardynamics.frontRearBrakeBalance * 2f * this.brake;
						}
						num10 = this.cardynamics.frontRearHandBrakeBalance * 2f * this.handbrake;
					}
					else
					{
						if (this.cardynamics.frontRearBrakeBalance >= 0.9f || this.cardynamics.frontRearBrakeBalance <= 0.1f)
						{
							num9 = (1f - this.cardynamics.frontRearBrakeBalance) * 2f * this.brake;
						}
						num10 = (1f - this.cardynamics.frontRearHandBrakeBalance) * 2f * this.handbrake;
					}
					if (num9 < 1f)
					{
						num9 = 1f;
					}
					if (num10 < 1f)
					{
						num10 = 1f;
					}
					float num11 = num4 * num8 * this.m_gripMaterial * this.forwardGripFactor * Mathf.Max(num9, num10);
					float num12 = this.totalFrictionTorque;
					float d2 = num11;
					if (num12 < Mathf.Abs(num11))
					{
						d2 = num12 * Mathf.Sign(num11);
					}
					if (!this.onDyno)
					{
						this.body.AddForceAtPosition(d2 * lhs * Mathf.Max(this.brake, this.handbrake), this.modelPosition);
					}
				}
			}
			this.longitunalSlipVelo = Mathf.Abs(this.wheelTireVelo - this.wheelRoadVelo);
			this.lateralSlipVelo = Vector3.Dot(this.wheelVelo, this.trs.right);
			float num13 = this.longitunalSlipVelo * this.longitunalSlipVelo;
			float num14 = this.lateralSlipVelo * this.lateralSlipVelo;
			this.slipVelo = Mathf.Sqrt(num13 + num14);
			this.slipVeloSmoke = Mathf.Sqrt(num13 + Mathf.Abs(this.lateralSlipVelo) * 0.001f);
			if (this.skidmarks != null && !this.onDyno)
			{
				this.CalcSkidmarks();
			}
		}
		else
		{
			this.compression = 0f;
			this.normalForce = 0f;
			this.roadTorqueImpulse = 0f;
			this.wheelImpulse = 0f;
			this.wheelTireVelo = (this.wheelRoadVelo = (this.absRoadVelo = (this.wheelRoadVeloLat = 0f)));
			this.wheelVelo = Vector3.zero;
			this.relaxLong = (this.relaxLat = (this.tireDeflection = (this.lateralTireDeflection = 0f)));
			this.suspensionForce = 0f;
			this.roadDistance = 0f;
			this.radiusLoaded = this.radius;
			this.springLength = this.suspensionTravel;
			this.roadForce = Vector3.zero;
			this.Fx = (this.Fy = 0f);
			this.slipAngle = (this.slipRatio = 0f);
			this.idealSlipRatio = (this.idealSlipAngle = 0f);
			if (this.suspensionLineRenderer != null)
			{
				this.suspensionLineRenderer.enabled = false;
			}
			this.lastSkid = -1;
			this.slipRatio = 0f;
			this.slipVelo = 0f;
			this.longitudinalSlip = 0f;
			this.lateralSlip = 0f;
			this.slipVeloSmoke = 0f;
			this.rimScraping = false;
			this.angularVelocity += (this.lockingTorqueImpulse - this.roadTorqueImpulse) / this.totalRotationalInertia;
			if (Mathf.Abs(this.angularVelocity) > this.frictionAngularDelta)
			{
				this.angularVelocity -= this.frictionAngularDelta * Mathf.Sign(this.angularVelocity);
			}
			else
			{
				this.angularVelocity = 0f;
			}
		}
	}

	private float BumpStopForce(float overtravel)
	{
		float num = this.body.mass / (float)this.axlesNumber / (float)this.axleWheelsLength;
		float num2 = num * -Physics.gravity.y * 32f * Mathf.Clamp01(this.cardynamics.fixedTimeStepScalar * 2f) * (float)this.axleWheelsLength;
		float num3 = num2 * (overtravel + 0.01f);
		float num4 = 2f * Mathf.Sqrt(num * num2);
		float num5;
		if (this.cos >= 0.8f)
		{
			num5 = -Vector3.Dot(this.wheelVelo, this.groundNormal) * this.cos;
		}
		else
		{
			num5 = -Vector3.Dot(this.wheelVelo, this.up);
		}
		float num6 = num4 * this.cardynamics.fixedTimeStepScalar * num5;
		return num3 + num6;
	}

	private float CalculateFractionalMass()
	{
		float num = this.cardynamics.frontRearWeightRepartition;
		if (num == 0f || num == 1f)
		{
			num = 0.5f;
		}
		float num2;
		if (this.wheelPos == WheelPos.FRONT_LEFT || this.wheelPos == WheelPos.FRONT_RIGHT)
		{
			num2 = num / (float)this.axles.frontAxle.wheels.Length;
		}
		else
		{
			num2 = (1f - num) / (float)this.axles.rearAxle.wheels.Length;
		}
		return num2 * this.body.mass;
	}

	private void CalcSkidmarks()
	{
		if (this.slipVelo > this.slipVeloThreshold)
		{
			this.slipSkidAmount = (this.slipVelo - this.slipVeloThreshold) / 15f;
			this.skidmarks.markWidth = this.width;
			this.lastSkid = this.skidmarks.AddSkidMark(this.hitDown.point, this.hitDown.normal, this.slipSkidAmount, this.lastSkid);
		}
		else
		{
			this.lastSkid = -1;
		}
	}

	private void CalcSkidSmoke()
	{
		if (this.slipVeloSmoke > this.slipVeloThreshold && this.isSkidSmoke)
		{
			this.slipSmokeAmount = (this.slipVeloSmoke - this.slipVeloThreshold) / 15f;
			Vector3 vector = this.myTransform.TransformDirection(this.skidSmoke.localVelocity) + this.skidSmoke.worldVelocity;
			this.skidSmoke.Emit(this.hitDown.point + new Vector3(UnityEngine.Random.Range(-0.1f, 0.1f), UnityEngine.Random.Range(-0.1f, 0.1f), UnityEngine.Random.Range(-0.1f, 0.1f)), vector + this.wheelVelo * 0.05f, UnityEngine.Random.Range(this.skidSmoke.minSize, this.skidSmoke.maxSize) * Mathf.Clamp(this.slipSmokeAmount * 0.1f, 0.5f, 1f), UnityEngine.Random.Range(this.skidSmoke.minEnergy, this.skidSmoke.maxEnergy), Color.white);
		}
	}

	private float SuspensionForce(float compression)
	{
		this.springForce = this.suspensionRate * compression;
		float num = this.springForce;
		this.normalVelocity -= this.deltaVelocity * 0.05f;
		this.normalVelocity -= this.deflectionVelocity;
		float transitionDamperVelo = this.cardynamics.transitionDamperVelo;
		float num2;
		if (this.normalVelocity > 0f)
		{
			if (this.normalVelocity < transitionDamperVelo)
			{
				num2 = this.normalVelocity * this.bumpRate;
			}
			else
			{
				num2 = (this.normalVelocity - transitionDamperVelo) * this.bumpRate * this.fastBumpFactor + transitionDamperVelo * this.bumpRate;
			}
		}
		else if (this.normalVelocity > -transitionDamperVelo)
		{
			num2 = this.normalVelocity * this.reboundRate;
		}
		else
		{
			num2 = (this.normalVelocity + transitionDamperVelo) * this.reboundRate * this.fastReboundFactor - transitionDamperVelo * this.reboundRate;
		}
		num += num2;
		num += this.antiRollBarForce;
		this.suspensionForce = num;
		if (this.suspensionForce < 0f)
		{
			this.suspensionForce = 0f;
		}
		float num3 = 0f;
		if (this.pressure != 0f && this.tirePressureEnabled && !this.tirePuncture)
		{
			float num4 = 150f * this.cardynamics.invFixedTimeStepScalar;
			float num5 = (this.mass >= num4) ? this.mass : num4;
			float num6 = (this.suspensionForce - this.tireForce) / num5;
			this.deflectionVelocity += num6 * Time.deltaTime;
			this.springLength += (this.deflectionVelocity - this.normalVelocity) * Time.deltaTime;
			if (this.springLength <= 0f)
			{
				this.springLength = 0f;
				num3 = this.tireForce - this.suspensionForce + num2;
				if (num3 < 0f)
				{
					num3 = 0f;
				}
			}
			else if (this.springLength > this.suspensionTravel)
			{
				this.springLength = this.suspensionTravel;
			}
			else if (this.radiusLoaded == this.radius - this.sidewallHeight)
			{
				this.springLength = this.roadDistance - this.radiusLoaded;
			}
			else if (this.radiusLoaded > this.radius)
			{
				this.springLength += this.radiusLoaded - this.radius;
			}
			if (this.cardynamics.invFixedTimeStepScalar >= 1f)
			{
				this.deflectionVelocity = 0f;
			}
		}
		this.suspensionForce += num3;
		return this.suspensionForce;
	}

	private float TireForce()
	{
		this.radiusLoaded = this.roadDistance - this.springLength;
		this.radiusLoaded = Mathf.Clamp(this.radiusLoaded, this.radius - this.sidewallHeight, this.radius);
		this.tireDeflection = this.radius - this.radiusLoaded;
		this.tireDeflection = Mathf.Clamp(this.tireDeflection, 0f, this.sidewallHeight);
		float num = this.verticalTireStiffness * this.tireDeflection;
		float num2 = this.deflectionVelocity * this.tireDampingRate;
		num += num2;
		this.tireForce = num;
		if (this.tireForce < 0f)
		{
			this.tireForce = 0f;
		}
		return this.tireForce;
	}

	public void UpdateModelTransform()
	{
		if (this.model)
		{
			this.modelTransform = this.model.transform;
		}
	}

	[HideInInspector]
	public WheelPos wheelPos;

	[HideInInspector]
	public PhysicMaterial physicMaterial;

	public GameObject model;

	public GameObject caliperModel;

	private LineRenderer suspensionLineRenderer;

	[HideInInspector]
	public bool showForces;

	[HideInInspector]
	public bool isPowered;

	private float relaxLong;

	private float relaxLat;

	private float tireDeflection;

	private float lateralTireDeflection;

	private float lateralTireStiffness;

	private float longitudinalTireStiffness;

	private float overTurningMoment;

	[HideInInspector]
	public float pressure = 200f;

	[HideInInspector]
	public float optimalPressure = 200f;

	public bool tirePuncture;

	private float pressureFactor;

	[HideInInspector]
	public bool rimScraping;

	private float verticalTireStiffness;

	private float tireDampingRate;

	[HideInInspector]
	public bool tirePressureEnabled = true;

	private float cos;

	private float differentialSlipRatio;

	private float tanSlipAngle;

	private float deltaRatio1;

	private float deltaAngle1;

	private float localScale;

	private float lateralSlipVelo;

	private float longitunalSlipVelo;

	private float[] slipRatio_hat;

	private float[] slipAngle_hat;

	private Vector3 force;

	private Vector3 totalForce;

	[HideInInspector]
	public Vector3 pos;

	private Vector3 modelPosition;

	[HideInInspector]
	public float Fx;

	[HideInInspector]
	public float maxFx;

	[HideInInspector]
	public float Fy;

	[HideInInspector]
	public float maxFy;

	[HideInInspector]
	public float Mz;

	[HideInInspector]
	public float maxMz;

	private Vector3 latForce;

	private Vector3 longForce;

	private int layerMask;

	public bool onGroundDown;

	[HideInInspector]
	public RaycastHit hitDown;

	[HideInInspector]
	public float originalMass;

	public float mass = 50f;

	public float radius = 0.34f;

	public float rimRadius;

	private float sidewallHeight;

	public float width = 0.2f;

	[HideInInspector]
	public float suspensionTravel = 0.2f;

	[HideInInspector]
	public float suspensionRate = 20000f;

	[HideInInspector]
	public float bumpRate = 4000f;

	[HideInInspector]
	public float reboundRate = 4000f;

	[HideInInspector]
	public float fastBumpFactor = 0.3f;

	[HideInInspector]
	public float fastReboundFactor = 0.3f;

	[HideInInspector]
	public float rotationalInertia;

	[HideInInspector]
	public float totalRotationalInertia;

	[HideInInspector]
	public float brakeFrictionTorque = 1500f;

	[HideInInspector]
	public float handbrakeFrictionTorque;

	private float rollingResistanceTorque;

	[HideInInspector]
	public float rollingFrictionCoefficient = 0.018f;

	private float totalFrictionTorque;

	private float totalFrictionTorqueImpulse;

	private float frictionAngularDelta;

	private float staticFrictionCoefficient = 1f;

	[HideInInspector]
	public float gripMaterial = 1f;

	[HideInInspector]
	public float sidewaysGripFactor = 1f;

	[HideInInspector]
	public float forwardGripFactor = 1f;

	[HideInInspector]
	public float gripPressure = 1f;

	[HideInInspector]
	public float gripSlip;

	[HideInInspector]
	public float gripVelo;

	private float m_gripMaterial;

	[HideInInspector]
	public float maxSteeringAngle = 33f;

	[HideInInspector]
	public float[] a = new float[]
	{
		1.5f,
		-40f,
		1600f,
		2600f,
		8.7f,
		0.014f,
		-0.24f,
		1f,
		-0.03f,
		-0.0013f,
		-0.06f,
		-8.5f,
		-0.29f,
		17.8f,
		-2.4f
	};

	[HideInInspector]
	public float[] b = new float[]
	{
		1.5f,
		-80f,
		1950f,
		23.3f,
		390f,
		0.05f,
		0f,
		0.055f,
		-0.024f,
		0.014f,
		0.26f
	};

	[HideInInspector]
	public float[] c = new float[]
	{
		2.2f,
		-3.9f,
		-3.9f,
		-1.26f,
		-8.2f,
		0.025f,
		0f,
		0.044f,
		-0.58f,
		0.18f,
		0.043f,
		0.048f,
		-0.0035f,
		-0.18f,
		0.14f,
		-1.029f,
		0.27f,
		-1.1f
	};

	private CarDynamics cardynamics;

	private Drivetrain drivetrain;

	private PhysicMaterials physicMaterials;

	private Axles axles;

	private Transform myTransform;

	private float wheelFrictionTorque = 0.5f;

	[HideInInspector]
	public float lockingTorqueImpulse;

	[HideInInspector]
	public float roadTorqueImpulse;

	[HideInInspector]
	public float drivetrainInertia;

	public float brake;

	public float handbrake;

	public float steering;

	[HideInInspector]
	public float deltaSteering;

	[HideInInspector]
	public float antiRollBarForce;

	[HideInInspector]
	public float wheelImpulse;

	[HideInInspector]
	public float angularVelocity;

	private float oldAngularVelocity;

	[HideInInspector]
	public float slipVelo;

	private float slipVeloSmoke;

	private float slipVeloThreshold = 4f;

	[HideInInspector]
	public float slipRatio;

	[HideInInspector]
	public float slipAngle;

	[HideInInspector]
	public float longitudinalSlip;

	[HideInInspector]
	public float lateralSlip;

	[HideInInspector]
	public float idealSlipRatio;

	[HideInInspector]
	public float idealSlipAngle;

	private float slipSkidAmount;

	private float slipSmokeAmount;

	public float compression;

	private float overTravel;

	[HideInInspector]
	public float wheelTireVelo;

	[HideInInspector]
	public float wheelRoadVelo;

	[HideInInspector]
	public float absRoadVelo;

	[HideInInspector]
	public float dampAbsRoadVelo;

	[HideInInspector]
	public float wheelRoadVeloLat;

	[HideInInspector]
	public Vector3 wheelVelo;

	[HideInInspector]
	public Vector3 groundNormal;

	private float rotation;

	public float normalForce;

	private float suspensionForce;

	private float tireForce;

	private float bumpStopForce;

	private float springForce;

	private float criticalDamping;

	private float radialDampingRatio;

	private float normalVelocity;

	private float oldNormalVelocity;

	private float deltaVelocity;

	private float accel;

	private float nextVelocity;

	private float nextCompression;

	private float deflectionVelocity;

	private float inclination;

	[HideInInspector]
	public float camber;

	private Quaternion camberRotation;

	[HideInInspector]
	public float deltaCamber;

	private float inclination_sin;

	private float inclination_rad;

	private float roadDistance;

	private float springLength;

	private float radiusLoaded;

	private Vector3 roadForce;

	private Vector3 up;

	private Vector3 right;

	private Vector3 forwardNormal;

	private Vector3 rightNormal;

	private Quaternion localRotation = Quaternion.identity;

	private int lastSkid = -1;

	private Rigidbody body;

	private Transform trs;

	private Transform modelTransform;

	private Transform caliperModelTransform;

	private Skidmarks skidmarks;

	private ParticleEmitter skidSmoke;

	private bool isSkidSmoke = true;

	[HideInInspector]
	public int axleWheelsLength;

	[HideInInspector]
	public int axlesNumber;

	private float velo;

	private float B_;

	private float b_;

	public bool onDyno;
}
