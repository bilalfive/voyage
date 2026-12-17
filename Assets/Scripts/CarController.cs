using System;
using UnityEngine;

[RequireComponent(typeof(Axles))]
public abstract class CarController : MonoBehaviour
{
	protected abstract void GetInput(out float throttleInput, out float brakeInput, out float steerInput, out float handbrakeInput, out float clutchInput, out bool startEngineInput, out int targetGear);

	public void Start()
	{
		if (Application.platform != RuntimePlatform.WindowsEditor)
		{
			this.debug_steering = false;
		}
		this.body = GetComponent<Rigidbody>();
		this.cardynamics = (CarDynamics)base.gameObject.GetComponent(typeof(CarDynamics));
		this.drivetrain = (Drivetrain)base.gameObject.GetComponent(typeof(Drivetrain));
		this.axles = (Axles)base.gameObject.GetComponent(typeof(Axles));
		this.allWheels = this.axles.allWheels;
		this.myTransform = base.transform;
	}

	public void Update()
	{
		if (this.onDyno)
		{
			return;
		}
		int num;
		this.GetInput(out this.throttleInput, out this.brakeInput, out this.steerInput, out this.handbrakeInput, out this.clutchInput, out this.startEngineInput, out num);
		if (!this.drivetrain.changingGear && num != this.drivetrain.gear)
		{
			this.drivetrain.Shift(num);
		}
		if (this.drivetrain.automatic && this.drivetrain.autoReverse)
		{
			if (this.brakeInput > 0f && this.velo <= 0.5f)
			{
				this.reverse = true;
				if (this.drivetrain.gear != this.drivetrain.firstReverse)
				{
					this.drivetrain.Shift(this.drivetrain.firstReverse);
				}
			}
			if (this.throttleInput > 0f && this.velo <= 0.5f)
			{
				this.reverse = false;
				if (this.drivetrain.gear != this.drivetrain.first)
				{
					this.drivetrain.Shift(this.drivetrain.first);
				}
			}
			if (this.reverse)
			{
				float num2 = this.throttleInput;
				this.throttleInput = this.brakeInput;
				this.brakeInput = num2;
			}
		}
		else
		{
			this.reverse = false;
		}
		this.brakeKey = (this.brakeInput > 0f);
		this.accelKey = (this.throttleInput > 0f);
	}

	public void FixedUpdate()
	{
		if (this.onDyno)
		{
			return;
		}
		this.maxThrottle = 1f;
		this.oldSteering = this.steering;
		this.velo = this.cardynamics.velo;
		this.veloKmh = this.cardynamics.velo * 3.6f;
		bool flag = this.drivetrain.OnGround();
		if (this.smoothInput)
		{
			this.SmoothSteer();
			this.smoothThrottle();
			this.smoothBrakes();
		}
		else
		{
			this.steering = this.steerInput;
			this.brake = this.brakeInput;
			this.throttle = this.throttleInput;
			if (this.drivetrain.changingGear && this.drivetrain.automatic)
			{
				this.throttle = 0f;
			}
		}
		if (this.steerAssistance && this.drivetrain.ratio > 0f && this.veloKmh > this.SteerAssistanceMinVelocity)
		{
			this.SteerAssistance();
		}
		else
		{
			this.steerTimer = 0f;
			this.maxSteer = 1f;
		}
		this.TCSTriggered = false;
		if (this.TCS && this.drivetrain.ratio > 0f && this.drivetrain.clutch.GetClutchPosition() >= 0.9f && flag && this.throttle > this.drivetrain.idlethrottle && this.veloKmh > this.TCSMinVelocity)
		{
			this.DoTCS();
		}
		this.ESPTriggered = false;
		if (this.ESP && this.drivetrain.ratio > 0f && flag && this.veloKmh > this.ESPMinVelocity)
		{
			this.DoESP();
		}
		this.ABSTriggered = false;
		if (this.ABS && this.brake > 0f && this.veloKmh > this.ABSMinVelocity && flag)
		{
			this.DoABS();
		}
		float max;
		if (this.drivetrain.gearRatios[this.drivetrain.gear] > 0f)
		{
			max = this.maxThrottle;
		}
		else
		{
			max = this.maxThrottleInReverse;
		}
		if (this.drivetrain.revLimiterTriggered)
		{
			this.throttle = 0f;
		}
		else if (this.drivetrain.revLimiterReleased)
		{
			this.throttle = this.throttleInput;
		}
		else
		{
			this.throttle = Mathf.Clamp(this.throttle, this.drivetrain.idlethrottle, max);
		}
		this.brake = Mathf.Clamp01(this.brake);
		this.steering = Mathf.Clamp(this.steering, -1f, 1f);
		this.deltaSteering = this.steering - this.oldSteering;
		foreach (Wheel wheel in this.allWheels)
		{
			if (!this.ABS || this.veloKmh <= this.ABSMinVelocity || this.brakeInput <= 0f)
			{
				wheel.brake = this.brake;
			}
			wheel.handbrake = this.handbrakeInput;
			wheel.steering = this.steering;
			wheel.deltaSteering = this.deltaSteering;
		}
		this.drivetrain.throttle = this.throttle;
		if (this.drivetrain.clutch != null && (this.clutchInput != 0f || !this.drivetrain.autoClutch))
		{
			this.drivetrain.clutch.SetClutchPosition(1f - this.clutchInput);
		}
		this.drivetrain.startEngine = this.start_engine;
	}

	private void SteerAssistance()
	{
		float num = 0f;
		foreach (Wheel wheel in this.allWheels)
		{
			num += wheel.lateralSlip;
		}
		num /= (float)this.allWheels.Length;
		this.maxSteer = Mathf.Clamp(1f - Mathf.Abs(num), -1f, 1f);
		if (this.steerTimer <= 1f)
		{
			this.steerTimer += Time.deltaTime;
			this.maxSteer = 1f - this.steerTimer + this.steerTimer * this.maxSteer;
		}
		this.oldSteering = this.steering;
		float num2 = Mathf.Sign(num);
		if (this.maxSteer > 0f)
		{
			this.steering = Mathf.Clamp(this.steering, -this.maxSteer, this.maxSteer);
		}
		else
		{
			this.steering = Mathf.Clamp(this.steering, num2 * this.maxSteer / 2f, num2 * this.maxSteer / 2f);
		}
		this.steeringVelo = this.steering - this.oldSteering;
		float num3 = 40f * this.cardynamics.fixedTimeStepScalar;
		float num4 = this.steeringVelo * num3;
		float num5 = num4;
		this.steering -= num5 * Time.deltaTime;
	}

	private void SmoothSteer()
	{
		if (this.debug_steering)
		{
			this.steerReleaseTime = 1000000f;
		}
		else
		{
			this.steerReleaseTime = 0.3f;
		}
		if (this.steerInput < this.steering)
		{
			float num = (this.steering <= 0f) ? (1f / (this.steerTime + this.veloSteerTime * this.velo)) : (1f / (this.steerReleaseTime + this.veloSteerReleaseTime * this.velo));
			if (this.steerInput < 0f && this.steering > 0f)
			{
				num *= 1f + Mathf.Abs(Mathf.Abs(this.steering) - Mathf.Abs(this.steerInput)) * this.steerCorrectionFactor;
			}
			this.steering -= num * Time.deltaTime;
			if (this.steerInput > this.steering)
			{
				this.steering = this.steerInput;
			}
		}
		else if (this.steerInput > this.steering)
		{
			float num = (this.steering >= 0f) ? (1f / (this.steerTime + this.veloSteerTime * this.velo)) : (1f / (this.steerReleaseTime + this.veloSteerReleaseTime * this.velo));
			if (this.steerInput > 0f && this.steering < 0f)
			{
				num *= 1f + Mathf.Abs(Mathf.Abs(this.steering) - Mathf.Abs(this.steerInput)) * this.steerCorrectionFactor;
			}
			this.steering += num * Time.deltaTime;
			if (this.steerInput < this.steering)
			{
				this.steering = this.steerInput;
			}
		}
	}

	private void smoothThrottle()
	{
		if (this.throttleInput > 0f && (!this.drivetrain.changingGear || !this.drivetrain.automatic))
		{
			if (this.throttleInput < this.throttle)
			{
				this.throttle -= Time.deltaTime / this.throttleReleaseTime;
				if (this.throttleInput > this.throttle)
				{
					this.throttle = this.throttleInput;
				}
			}
			else if (this.throttleInput > this.throttle)
			{
				this.throttle += Time.deltaTime / this.throttleTime;
				if (this.throttleInput < this.throttle)
				{
					this.throttle = this.throttleInput;
				}
			}
		}
		else
		{
			this.throttle -= Time.deltaTime / this.throttleReleaseTime;
		}
	}

	private void smoothBrakes()
	{
		if (this.brakeInput > 0f)
		{
			if (this.brakeInput < this.brake)
			{
				this.brake -= Time.deltaTime / this.brakesReleaseTime;
				if (this.brakeInput > this.brake)
				{
					this.brake = this.brakeInput;
				}
			}
			else if (this.brakeInput > this.brake)
			{
				this.brake += Time.deltaTime / this.brakesTime;
				if (this.brakeInput < this.brake)
				{
					this.brake = this.brakeInput;
				}
			}
		}
		else
		{
			this.brake -= Time.deltaTime / this.brakesReleaseTime;
		}
	}

	private void DoABS()
	{
		foreach (Wheel wheel in this.allWheels)
		{
			float num = -wheel.longitudinalSlip;
			if (num >= 1f + this.ABSThreshold)
			{
				wheel.brake = 0f;
				this.ABSTriggered = true;
			}
			else
			{
				wheel.brake = this.brake;
				this.ABSTriggered = false;
			}
		}
	}

	private void DoTCS()
	{
		float num = 0f;
		foreach (Wheel wheel in this.drivetrain.poweredWheels)
		{
			float num2 = Mathf.Max(wheel.longitudinalSlip, Mathf.Abs(wheel.lateralSlip));
			if (num2 > num)
			{
				num = num2;
			}
		}
		this.TCSTriggered = false;
		float num3 = num - this.TCSThreshold - this.externalTCSThreshold;
		if (num3 > 1f)
		{
			this.maxThrottle = Mathf.Clamp(2f - num3, 0f, 1f);
			if (this.maxThrottle > 0.9f)
			{
				this.maxThrottle = 1f;
			}
			else
			{
				this.TCSTriggered = true;
			}
		}
	}

	private void DoESP()
	{
		Vector3 forward = this.myTransform.forward;
		Vector3 vector = this.body.velocity;
		vector -= this.myTransform.up * Vector3.Dot(vector, this.myTransform.up);
		vector.Normalize();
		float num = 0f;
		if (this.velo > 1f)
		{
			num = -Mathf.Asin(Vector3.Dot(Vector3.Cross(forward, vector), this.myTransform.up));
		}
		this.ESPTriggered = false;
		if (num > 0.1f)
		{
			if (this.axles.frontAxle.leftWheel)
			{
				this.axles.frontAxle.leftWheel.brake = Mathf.Clamp01(this.axles.frontAxle.leftWheel.brake + Mathf.Abs(num) * this.ESPStrength);
			}
			this.maxThrottle = Mathf.Max(this.maxThrottle - num * this.ESPStrength, this.drivetrain.idlethrottle);
			this.ESPTriggered = true;
		}
		else if (num < -0.1f)
		{
			if (this.axles.frontAxle.rightWheel)
			{
				this.axles.frontAxle.rightWheel.brake = Mathf.Clamp01(this.axles.frontAxle.rightWheel.brake + Mathf.Abs(num) * this.ESPStrength);
			}
			this.maxThrottle = Mathf.Max(this.maxThrottle + num * this.ESPStrength, this.drivetrain.idlethrottle);
			this.ESPTriggered = true;
		}
	}

	private float steerTimer;

	private Wheel[] allWheels;

	private Transform myTransform;

	[HideInInspector]
	public float brake;

	[HideInInspector]
	public float throttle;

	[HideInInspector]
	public float steering;

	private float oldSteering;

	private float deltaSteering;

	private float steeringVelo;

	private float maxSteer = 1f;

	private float maxThrottle = 1f;

	[HideInInspector]
	public bool brakeKey;

	[HideInInspector]
	public bool accelKey;

	[HideInInspector]
	public float steerInput;

	[HideInInspector]
	public float brakeInput;

	[HideInInspector]
	public float throttleInput;

	[HideInInspector]
	public float handbrakeInput;

	[HideInInspector]
	public float clutchInput;

	[HideInInspector]
	public bool startEngineInput;

	private Rigidbody body;

	protected Drivetrain drivetrain;

	private CarDynamics cardynamics;

	private Axles axles;

	private float velo;

	public float veloKmh;

	public bool smoothInput = true;

	public float throttleTime = 0.1f;

	public float throttleReleaseTime = 0.1f;

	public float maxThrottleInReverse = 1f;

	public float brakesTime = 0.1f;

	public float brakesReleaseTime = 0.1f;

	public float steerTime = 0.1f;

	public float steerReleaseTime = 0.1f;

	public float veloSteerTime = 0.05f;

	public float veloSteerReleaseTime = 0.05f;

	public float steerCorrectionFactor;

	public bool steerAssistance = true;

	public float SteerAssistanceMinVelocity = 20f;

	public bool TCS = true;

	[HideInInspector]
	public bool TCSTriggered;

	public float TCSThreshold;

	public float TCSMinVelocity = 20f;

	[HideInInspector]
	public float externalTCSThreshold;

	public bool ABS = true;

	[HideInInspector]
	public bool ABSTriggered;

	public float ABSThreshold;

	public float ABSMinVelocity = 20f;

	public bool ESP = true;

	[HideInInspector]
	public bool ESPTriggered;

	public float ESPStrength = 2f;

	public float ESPMinVelocity = 35f;

	[HideInInspector]
	public bool reverse;

	public bool start_engine;

	public bool onDyno;

	public bool debug_steering;
}
