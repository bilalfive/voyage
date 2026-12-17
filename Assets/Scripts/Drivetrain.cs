using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Axles))]
public class Drivetrain : MonoBehaviour
{
	private float Sqr(float x)
	{
		return x * x;
	}

	public float fuelConsumptionAtCostantSpeed
	{
		get
		{
			return this._fuelConsumptionAtCostantSpeed;
		}
		set
		{
			if (value < 0f)
			{
				this._fuelConsumptionAtCostantSpeed = 0f;
			}
			else
			{
				this._fuelConsumptionAtCostantSpeed = value;
			}
		}
	}

	public float fuelConsumptionSpeed
	{
		get
		{
			return this._fuelConsumptionSpeed;
		}
		set
		{
			if (value < 1f)
			{
				this._fuelConsumptionSpeed = 1f;
			}
			else
			{
				this._fuelConsumptionSpeed = value;
			}
		}
	}

	private void Awake()
	{
		this.body = GetComponent<Rigidbody>();
		this.myTransform = base.transform;
		this.clutch = new Clutch();
		this.carController = base.GetComponent<CarController>();
		this.ax = base.GetComponent<AxisCarController>();
		this.axles = base.GetComponent<Axles>();
		this.fuelTanks = base.GetComponentsInChildren<FuelTank>();
		this.poweredWheels = this.axles.rearAxle.wheels;
	}

	private void Start()
	{
		if (this.shiftUpRPM == 0f)
		{
			this.shiftUpRPM = this.maxRPM;
		}
		bool flag = false;
		for (int i = 0; i < this.gearRatios.Length; i++)
		{
			if (this.gearRatios[i] == 0f)
			{
				this.neutral = i;
				this.first = this.neutral + 1;
				this.firstReverse = this.neutral - 1;
				flag = true;
			}
		}
		if (!flag)
		{
			UnityEngine.Debug.LogError("UnityCar: Neutral gear (a gear with value 0) is missing in gearRatios array. Neutral gear is mandatory (" + this.myTransform.name + ")");
		}
		this.CalcengineMaxTorque(1f, true);
		this.SetTransmission(this.transmission);
		if (this.clutch.maxTorque == 0f)
		{
			this.CalcClutchTorque();
		}
		if (this.shiftTime == 0f)
		{
			this.shiftTime = 0.5f;
		}
		this.lastGearRatio = this.gearRatios[this.gearRatios.Length - 1] * this.finalDriveRatio;
		this.fuelConsumptionAtCostantSpeed = this.fuelConsumptionAtCostantSpeed;
		this.fuelConsumptionSpeed = this.fuelConsumptionSpeed;
		this.RPMAtSpeedInLastGear = this.CalcRPMAtSpeedInLastGear(this.fuelConsumptionSpeed);
		this.secondsToCover100Km = 100f / this.fuelConsumptionSpeed * 3600f;
		this.CalcIdleThrottle();
		this.DisengageClutch();
		this.StartEngine();
	}

	public void ShowEngineTorqueToDebug()
	{
	}

	public float CalcRPMAtSpeedInLastGear(float speed)
	{
		if (speed > 0f)
		{
			return speed / (this.axles.frontAxle.leftWheel.radius * 2f * 0.1885f / (Mathf.Abs(this.gearRatios[this.gearRatios.Length - 1]) * this.finalDriveRatio));
		}
		return 0f;
	}

	public void CalcClutchTorque()
	{
		this.clutchMaxTorque = Mathf.Round(this.maxNetTorque * 5f) * this.powerMultiplier;
		this.clutch.maxTorque = this.clutchMaxTorque;
	}

	public void SetTransmission(Drivetrain.Transmissions transmission)
	{
		foreach (Wheel wheel in this.axles.allWheels)
		{
			wheel.lockingTorqueImpulse = 0f;
			wheel.drivetrainInertia = 0f;
			wheel.isPowered = false;
		}
		if (transmission == Drivetrain.Transmissions.FWD)
		{
			foreach (Wheel wheel2 in this.axles.frontAxle.wheels)
			{
				wheel2.isPowered = true;
			}
			this.poweredWheels = this.axles.frontAxle.wheels;
			this.axles.frontAxle.powered = true;
			this.axles.rearAxle.powered = false;
			foreach (Axle axle in this.axles.otherAxles)
			{
				axle.powered = false;
			}
		}
		else if (transmission == Drivetrain.Transmissions.RWD)
		{
			List<Wheel> list = new List<Wheel>();
			foreach (Wheel wheel3 in this.axles.rearAxle.wheels)
			{
				wheel3.isPowered = true;
				list.Add(wheel3);
			}
			this.axles.frontAxle.powered = false;
			this.axles.rearAxle.powered = true;
			foreach (Axle axle2 in this.axles.otherAxles)
			{
				axle2.powered = true;
			}
			foreach (Axle axle3 in this.axles.otherAxles)
			{
				if (axle3.powered)
				{
					foreach (Wheel wheel4 in axle3.wheels)
					{
						wheel4.isPowered = true;
						list.Add(wheel4);
					}
				}
			}
			this.poweredWheels = list.ToArray();
		}
		else if (transmission == Drivetrain.Transmissions.XWD)
		{
			List<Wheel> list2 = new List<Wheel>();
			if (this.axles.frontAxle.powered)
			{
				foreach (Wheel wheel5 in this.axles.frontAxle.wheels)
				{
					wheel5.isPowered = true;
					list2.Add(wheel5);
				}
			}
			if (this.axles.rearAxle.powered)
			{
				foreach (Wheel wheel6 in this.axles.rearAxle.wheels)
				{
					wheel6.isPowered = true;
					list2.Add(wheel6);
				}
			}
			foreach (Axle axle4 in this.axles.otherAxles)
			{
				if (axle4.powered)
				{
					foreach (Wheel wheel7 in axle4.wheels)
					{
						wheel7.isPowered = true;
						list2.Add(wheel7);
					}
				}
			}
			this.poweredWheels = list2.ToArray();
		}
		else if (transmission == Drivetrain.Transmissions.AWD)
		{
			foreach (Wheel wheel8 in this.axles.allWheels)
			{
				wheel8.isPowered = true;
			}
			this.poweredWheels = this.axles.allWheels;
			this.axles.frontAxle.powered = true;
			this.axles.rearAxle.powered = true;
			foreach (Axle axle5 in this.axles.otherAxles)
			{
				axle5.powered = true;
			}
		}
		this.drivetrainFraction = 1f / (float)this.poweredWheels.Length;
	}

	public float CalcEngineTorque(float factor, float rpm)
	{
		float num = 0f;
		for (int i = 0; i < this.perfomance.Length - 1; i++)
		{
			if (this.perfomance[i].x < rpm && this.perfomance[i + 1].x > rpm)
			{
				num = Mathf.Lerp(this.perfomance[i].y, this.perfomance[i + 1].y, (rpm - this.perfomance[i].x) / (this.perfomance[i + 1].x - this.perfomance[i].x));
				if (this.actual_boost > 0f)
				{
					num += num * this.actual_boost;
				}
			}
		}
		return num;
	}

	public void StartEngine()
	{
		this.engineAngularVelo = this.minRPM * this.RPM2angularVelo * 1.5f;
		if (float.IsNaN(this.engineAngularVelo))
		{
			UnityEngine.Debug.Log("engineAngularVelo is Nan!");
		}
	}

	public void CalcIdleThrottle()
	{
		float num = 5f;
		float num2 = this.CalcEngineTorque(this.powerMultiplier, this.minRPM);
		this.idleNetTorque = num2 - num;
		this.idlethrottle = 0f;
		while (this.idlethrottle < 1f)
		{
			if (num2 * this.idlethrottle >= num)
			{
				break;
			}
			this.idlethrottle += 0.0001f;
		}
		this.idlethrottleMinRPMDown = this.idlethrottle;
	}

	private void FixedUpdate()
	{
		if (this.clutch == null)
		{
			this.clutch = new Clutch();
			this.CalcClutchTorque();
		}
		if (this.shifter)
		{
			this.automatic = false;
		}
		this.ratio = this.gearRatios[this.gear] * this.finalDriveRatio;
		if (this.rpm <= this.minRPM + this.maxRPM * 0.05f)
		{
			this.idlethrottle = this.idlethrottleMinRPMDown * ((this.minRPM + 500f - Mathf.Clamp(this.rpm, this.minRPM, this.rpm)) * 0.002f);
		}
		else
		{
			this.idlethrottle = 0f;
		}
		float num = this.engineInertia * this.powerMultiplier * this.externalMultiplier;
		float num2 = this.drivetrainInertia * this.powerMultiplier * this.externalMultiplier;
		this.velo = Mathf.Abs(this.myTransform.InverseTransformDirection(this.body.velocity).z);
		if ((this.rpm >= this.engageRPM || this.engaging) && this.autoClutch && this.carController.clutchInput == 0f && this.clutch.GetClutchPosition() != 1f && this.carController.handbrakeInput == 0f && this.ratio != 0f)
		{
			this.EngageClutch();
		}
		if (this.rpm <= this.disengageRPM && !this.engaging && this.autoClutch)
		{
			this.DisengageClutch();
		}
		if (this.changingGear)
		{
			this.DoGearShifting();
		}
		else
		{
			this.lastShiftTime = 0f;
		}
		if (this.automatic)
		{
			this.autoClutch = true;
			if (!this.CanShiftAgain)
			{
				this.TimeToShiftAgain = Mathf.Clamp01((Time.time - this.ShiftDelay) / (this.shiftTime + this.shiftTime / 2f));
				if (this.TimeToShiftAgain >= 1f)
				{
					this.CanShiftAgain = true;
				}
			}
			if (!this.changingGear)
			{
				if (this.rpm >= this.shiftUpRPM)
				{
					if (this.gear >= 0 && this.gear < this.gearRatios.Length - 1 && Mathf.Abs(this.slipRatio / this.idealSlipRatio) <= 1f && this.clutch.GetClutchPosition() != 0f && this.clutch.speedDiff < 50f && !this.engaging)
					{
						if (this.CanShiftAgain && this.OnGround())
						{
							if (this.gearRatios[this.gear] > 0f)
							{
								this.Shift(this.gear + 1);
							}
							else
							{
								this.Shift(this.gear - 1);
							}
						}
						this.CanShiftAgain = false;
						this.ShiftDelay = Time.time;
					}
				}
				else if (this.rpm <= this.shiftDownRPM && this.gear != this.first && this.gear != this.firstReverse && this.gear != this.neutral && this.gear > 0 && this.gear < this.gearRatios.Length && this.clutch.GetClutchPosition() != 0f && Mathf.Abs(this.clutch.speedDiff) < 50f && !this.engaging && this.CanShiftAgain && this.OnGround())
				{
					if (this.velo < 3f)
					{
						this.Shift(this.first);
					}
					else if (this.gearRatios[this.gear] > 0f)
					{
						this.Shift(this.gear - 1);
					}
					else
					{
						this.Shift(this.gear + 1);
					}
					this.CanShiftAgain = false;
					this.ShiftDelay = Time.time;
				}
			}
		}
		float num3 = 0f;
		this.wheelImpulse = 0f;
		this.rotationalInertia = 0f;
		this.wheelTireVelo = 0f;
		foreach (Wheel wheel in this.poweredWheels)
		{
			num3 += wheel.angularVelocity;
			this.wheelImpulse += wheel.wheelImpulse;
			this.rotationalInertia += wheel.rotationalInertia;
			this.wheelTireVelo += wheel.wheelTireVelo;
		}
		num3 *= this.drivetrainFraction;
		this.wheelTireVelo *= this.drivetrainFraction;
		float num4 = num2 + this.rotationalInertia;
		if (this.rpm < 20f && this.startTorque == 0f)
		{
			this.differentialSpeed = 0f;
			this.wheelImpulse = 0f;
			if (this.gear != 1)
			{
				this.Shift(1);
			}
		}
		this.clutchSpeed = this.differentialSpeed * this.ratio;
		this.fuel = true;
		if (this.fuelTanks.Length != 0)
		{
			float num5 = this.velo * 3.6f;
			float num6 = Mathf.Clamp(num5, 50f, num5) / this.fuelConsumptionSpeed;
			num6 *= num6;
			if (this.RPMAtSpeedInLastGear != 0f)
			{
				this.istantConsumption = this.rpm * this.throttle * this.fuelConsumptionAtCostantSpeed / (this.RPMAtSpeedInLastGear * this.secondsToCover100Km) * num6;
			}
			if (this.velo > 1f)
			{
				this.currentConsumption = this.istantConsumption / this.velo * 100000f;
			}
			else
			{
				this.currentConsumption = 0f;
			}
			this.fuel = false;
			foreach (FuelTank fuelTank in this.fuelTanks)
			{
				if (fuelTank.currentFuel != 0f)
				{
					this.fuel = true;
				}
			}
		}
		if (this.turboPressureMax > 0f)
		{
			this.CalcBoost();
		}
		this.torque = this.CalcEngineTorque(this.powerMultiplier, this.rpm) * (this.throttle + this.startThrottle) * (float)((!this.fuel) ? 0 : 1);
		this.frictionTorque = 10f;
		this.startThrottle = 0f;
		this.startTorque = 0f;
		this.netTorque = this.torque - this.frictionTorque;
		if (this.rpm < 20f && this.startTorque == 0f)
		{
			this.netTorque = 0f;
		}
		if (this.rpm < this.minRPM)
		{
			this.startThrottle = 1f - this.rpm / this.minRPM;
		}
		if (this.in_water)
		{
			this.engineAngularVelo = 0f;
		}
		if (this.startEngine && this.rpm < this.minRPM && Time.time > this.nextStartImpulse)
		{
			if (this.duration == 0f)
			{
				this.duration = Time.time + 0.1f;
			}
			if (Time.time > this.duration)
			{
				this.nextStartImpulse = Time.time + 0.2f;
			}
			this.startThrottle = 1f;
			this.startTorque = this.idleNetTorque * (float)((!this.fuel) ? 0 : 1);
		}
		else
		{
			this.duration = 0f;
		}
		this.netTorqueImpulse = (this.netTorque + this.startTorque) * Time.deltaTime;
		if (this.engineAngularVelo >= this.maxRPM * this.RPM2angularVelo)
		{
			if (this.revLimiterTime == 0f && this.revLimiter)
			{
				this.engineAngularVelo = this.maxRPM * this.RPM2angularVelo;
			}
			else
			{
				this.revLimiterTriggered = true;
			}
		}
		else if (this.engineAngularVelo <= this.minRPM * this.RPM2angularVelo && !this.canStall)
		{
			this.engineAngularVelo = this.minRPM * this.RPM2angularVelo;
		}
		else if (this.engineAngularVelo < 0f)
		{
			this.engineAngularVelo = 0f;
		}
		this.rpm = this.engineAngularVelo * this.angularVelo2RPM;
		if (this.ratio == 0f || this.clutch.GetClutchPosition() == 0f)
		{
			this.clutchDragImpulse = 0f;
			this.differentialSpeed = num3;
			if (this.autoClutch)
			{
				this.DisengageClutch();
			}
			this.body.AddTorque(-this.engineOrientation * Mathf.Min(Mathf.Abs(this.netTorque), 2000f) * Mathf.Sign(this.netTorque));
		}
		else
		{
			if (float.IsNaN(this.wheelImpulse))
			{
				this.wheelImpulse = 0f;
			}
			this.clutchDragImpulse = this.clutch.GetDragImpulse(this.engineAngularVelo, this.clutchSpeed, num, num4, this.ratio, this.wheelImpulse, this.netTorqueImpulse);
		}
		if (this.onDyno)
		{
			this.engineAngularVelo += this.netTorqueImpulse / (num + 5f);
		}
		else if (this.throttle == 0f)
		{
			if (this.ratio == 0f)
			{
				this.engineAngularVelo -= this.engineFrictionFactor * 1000f * num * Time.fixedDeltaTime;
			}
			else
			{
				this.engineAngularVelo += (this.netTorqueImpulse - this.clutchDragImpulse) / num - this.engineFrictionFactor * 150f * num * Time.fixedDeltaTime;
			}
		}
		else
		{
			this.engineAngularVelo += (this.netTorqueImpulse - this.clutchDragImpulse) / num;
		}
		this.differentialSpeed += (this.wheelImpulse + this.clutchDragImpulse * this.ratio) / num4;
		if (float.IsNaN(this.differentialSpeed))
		{
			this.differentialSpeed = 0f;
		}
		float num7 = this.differentialSpeed - num3;
		this.slipRatio = 0f;
		this.idealSlipRatio = 0f;
		float num8 = this.maxRPM / (Mathf.Abs(this.ratio) * this.angularVelo2RPM);
		foreach (Wheel wheel2 in this.poweredWheels)
		{
			if (this.revLimiter && wheel2.angularVelocity > num8)
			{
				wheel2.angularVelocity = num8;
			}
			this.lockingTorqueImpulse = (num3 - wheel2.angularVelocity) * this.differentialLockCoefficient * Time.deltaTime;
			wheel2.drivetrainInertia = num2 * this.ratio * this.ratio * this.drivetrainFraction * this.clutch.GetClutchPosition();
			wheel2.angularVelocity += num7;
			wheel2.lockingTorqueImpulse = this.lockingTorqueImpulse;
			this.slipRatio += wheel2.slipRatio * this.drivetrainFraction;
			this.idealSlipRatio += wheel2.idealSlipRatio * this.drivetrainFraction;
		}
		if (this.revLimiter)
		{
			if (this.revLimiterTriggered)
			{
				this.revLimiterReleased = false;
				this.timer += Time.deltaTime;
				if (this.timer >= this.revLimiterTime)
				{
					this.timer = 0f;
					this.revLimiterTriggered = false;
					this.revLimiterReleased = true;
				}
			}
			else
			{
				this.revLimiterReleased = false;
			}
		}
		else
		{
			this.revLimiterTriggered = false;
			this.revLimiterReleased = false;
		}
	}

	private void DoGearShifting()
	{
		if (this.shiftImmediately)
		{
			if (this.blowOffPlay = false)
			{
				this.blowOffPlay = true;
			}
			this.gear = this.nextGear;
			if (this.nextGear != this.neutral)
			{
				this.shiftTriggered = true;
			}
			this.changingGear = false;
		}
		else if (this.throttle <= this.idlethrottle + this.idlethrottle / 10f || !this.automatic)
		{
			if (this.lastShiftTime == 0f)
			{
				this.lastShiftTime = Time.time;
			}
			this.shiftTimer = (Time.time - this.lastShiftTime) / this.shiftTime;
			if (this.shiftTimer < 1f)
			{
				this.DisengageClutch();
			}
			if (this.shiftTimer >= 0.33f)
			{
				this.gear = this.neutral;
			}
			if (this.shiftTimer >= 0.66f)
			{
				this.gear = this.nextGear;
				if (!this.soundPlayed)
				{
					this.shiftTriggered = true;
				}
			}
			if (this.shiftTimer >= 1f && (this.rpm < this.engageRPM || this.carController.clutchInput != 0f))
			{
				this.changingGear = false;
			}
		}
	}

	private void EngageClutch()
	{
		this.engaging = true;
		int num = 1;
		if (this.rpm < this.maxRPM / 2f)
		{
			this.clutchEngageSpeed = Mathf.Clamp(this.clutchDragImpulse / this.netTorqueImpulse, Time.fixedDeltaTime * 2f, 1f);
			if (this.clutchDragImpulse < this.netTorqueImpulse || this.netTorque < 1f)
			{
				num = 1;
			}
			else
			{
				num = -1;
			}
		}
		else
		{
			this.clutchEngageSpeed = 0.1f;
		}
		if (this.clutchEngageSpeed != 0f)
		{
			this.clutchPosition += Time.deltaTime / this.clutchEngageSpeed * (float)num;
		}
		this.clutchPosition = Mathf.Clamp01(this.clutchPosition);
		this.clutch.SetClutchPosition(this.clutchPosition);
		if (this.clutchPosition == 1f)
		{
			this.engaging = false;
			this.changingGear = false;
		}
	}

	private void DisengageClutch()
	{
		this.clutchPosition = 0f;
		this.clutch.SetClutchPosition(this.clutchPosition);
	}

	public bool OnGround()
	{
		bool flag = false;
		if (this.poweredWheels != null)
		{
			foreach (Wheel wheel in this.poweredWheels)
			{
				flag = wheel.onGroundDown;
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	public void Shift(int m_gear)
	{
		if (m_gear <= this.gearRatios.Length - 1 && m_gear >= 0 && !this.changingGear)
		{
			if (this.autoClutch || this.clutch.GetClutchPosition() == 0f)
			{
				this.soundPlayed = false;
				this.boffsoundPlayed = false;
				this.changingGear = true;
				this.nextGear = m_gear;
				if (this.nextGear == this.neutral || (this.gear == this.neutral && this.nextGear == this.first) || (this.gear == this.neutral && this.nextGear == this.firstReverse) || this.shifter)
				{
					this.shiftImmediately = true;
				}
				else
				{
					this.shiftImmediately = false;
				}
			}
		}
	}

	private void CalcBoost()
	{
		if (this.ax.throttle_pedal || this.onDyno || this.ax.accelKey)
		{
			if (this.gear == 1)
			{
				this.CalcBoostPressure();
				this.newboost *= 0.05f;
			}
			else
			{
				this.CalcBoostPressure();
			}
		}
		else
		{
			if (this.gear == 0)
			{
				this.newboost = -0.8f;
			}
			if (this.gear > 1)
			{
				this.newboost = -1f;
			}
		}
		if (this.newboost < 0f && this.boost > 1f)
		{
			this.blowOffPlay = true;
			this.boffsoundPlayed = false;
		}
		this.boost = Mathf.Lerp(this.boost, this.newboost, 2f * Time.deltaTime);
		this.actual_boost = this.boost;
	}

	private void CalcBoostPressure()
	{
		this.turbo_start_rpm = 3000f * this.turbo_engine_capacity_for_3000rpm_start / this.EngineCapacity;
		this.turbo_end_rpm = this.maxRPM * this.turbo_engine_capacity_for_3000rpm_start / this.EngineCapacity * 0.95f;
		if (this.rpm < this.turbo_start_rpm - 1000f)
		{
			this.newboost = 0f;
		}
		if (this.rpm > this.turbo_start_rpm - 1000f && this.rpm <= this.turbo_start_rpm)
		{
			this.newboost = this.turboPressureMax / 2f * (this.rpm - (this.turbo_start_rpm - 1000f)) / 1000f;
		}
		if (this.rpm > this.turbo_start_rpm && this.rpm <= this.turbo_end_rpm)
		{
			this.newboost = this.turboPressureMax / 2f + this.turboPressureMax / 2f * (this.rpm - this.turbo_start_rpm) / (this.turbo_end_rpm - this.turbo_start_rpm);
		}
		if (this.rpm > this.turbo_end_rpm)
		{
			this.newboost = this.turboPressureMax - this.turboPressureMax * (this.rpm - this.turbo_end_rpm) / this.turbo_end_rpm;
		}
	}

	public void LogCurve()
	{
	}

	public float CalcEngineFrictionTorque(float factor, float rpm)
	{
		float num = 0.1f;
		if (rpm < this.minRPM)
		{
			num = 1f - 0.9f * (rpm / this.minRPM);
		}
		return this.maxPowerEngineTorque * factor * this.engineFrictionFactor * (num + (1f - num) * rpm / this.maxRPM);
	}

	private void CalcengineMaxTorque(float powerMultiplier, bool setMaxTorque)
	{
		for (float num = this.minRPM; num < this.maxRPM; num += 1f)
		{
			float num2 = this.CalcEngineTorque(powerMultiplier, num) - this.CalcEngineFrictionTorque(powerMultiplier, num);
			float num3 = this.CalcEngineTorque(powerMultiplier, num + 1f) - this.CalcEngineFrictionTorque(powerMultiplier, num + 1f);
			if (num3 > num2)
			{
				this.maxNetTorqueRPM = num + 1f;
				this.maxNetTorque = num3;
			}
			if (setMaxTorque)
			{
				num2 = this.CalcEngineTorque(powerMultiplier, num);
				num3 = this.CalcEngineTorque(powerMultiplier, num + 1f);
				if (num3 > num2)
				{
					this.maxTorqueRPM = num + 1f;
					this.maxTorque = num3;
				}
			}
		}
	}

	public Vector2[] perfomance;

	[HideInInspector]
	public Clutch clutch;

	[HideInInspector]
	public CarController carController;

	private Axles axles;

	[HideInInspector]
	public FuelTank[] fuelTanks;

	[HideInInspector]
	private AxisCarController ax;

	private Rigidbody body;

	private Transform myTransform;

	[HideInInspector]
	public Wheel[] poweredWheels;

	[HideInInspector]
	public float maxNetPower;

	[HideInInspector]
	public float maxNetPowerRPM;

	[HideInInspector]
	public float maxNetTorque;

	[HideInInspector]
	public float maxNetTorqueRPM;

	[HideInInspector]
	public float torque;

	private float netTorque;

	private float netTorqueImpulse;

	[HideInInspector]
	public float wheelTireVelo;

	public float minRPM = 1000f;

	public float maxRPM = 6000f;

	public bool canStall;

	public bool startEngine;

	public bool revLimiter;

	public float revLimiterTime = 0.1f;

	[HideInInspector]
	public bool revLimiterTriggered;

	[HideInInspector]
	public bool revLimiterReleased;

	private float timer;

	public float engineInertia = 0.3f;

	public float drivetrainInertia = 0.02f;

	private float rotationalInertia;

	public float engineFrictionFactor = 0.25f;

	public Vector3 engineOrientation = Vector3.forward;

	public Drivetrain.Transmissions transmission;

	public float[] gearRatios = new float[]
	{
		-2.66f,
		0f,
		2.66f,
		1.91f,
		1.39f,
		1f,
		0.71f
	};

	[HideInInspector]
	public int neutral = 1;

	[HideInInspector]
	public int first;

	[HideInInspector]
	public int firstReverse;

	public float finalDriveRatio = 6.09f;

	public float differentialLockCoefficient = 80f;

	public bool shifter;

	public bool automatic = true;

	public bool autoReverse = true;

	public float shiftDownRPM = 2000f;

	public float shiftUpRPM;

	public float shiftTime = 0.5f;

	[HideInInspector]
	public float clutchMaxTorque;

	public bool autoClutch = true;

	public float engageRPM = 1500f;

	public float disengageRPM = 1000f;

	public float _fuelConsumptionAtCostantSpeed = 4.3f;

	public float _fuelConsumptionSpeed = 130f;

	public float currentConsumption;

	[HideInInspector]
	public float istantConsumption;

	[HideInInspector]
	public float RPMAtSpeedInLastGear;

	private float secondsToCover100Km;

	[HideInInspector]
	public float clutchEngageSpeed;

	private float clutchPosition;

	public float throttle;

	public float idlethrottle;

	private float idlethrottleMinRPMDown;

	private float idleNetTorque;

	public float startTorque;

	private float startThrottle;

	private float nextStartImpulse;

	private float duration;

	[HideInInspector]
	public bool shiftTriggered;

	[HideInInspector]
	public bool soundPlayed;

	[HideInInspector]
	public bool boffsoundPlayed;

	[HideInInspector]
	public float clutchDragImpulse;

	[HideInInspector]
	public bool blowOffPlay;

	private float wheelImpulse;

	private float TransferredTorque;

	[HideInInspector]
	public float differentialSpeed;

	private float clutchSpeed;

	[HideInInspector]
	public bool engaging;

	private float shiftTimer;

	private float TimeToShiftAgain;

	[HideInInspector]
	public bool CanShiftAgain = true;

	private float ShiftDelay = -1f;

	private float lastShiftTime = -1f;

	public int gear = 1;

	public float rpm;

	private float slipRatio;

	private float idealSlipRatio;

	private float engineAngularVelo;

	[HideInInspector]
	public float angularVelo2RPM = 9.549296f;

	[HideInInspector]
	public float RPM2angularVelo = 0.104719758f;

	[HideInInspector]
	public float KW2CV = 1.359f;

	[HideInInspector]
	public float CV2KW = 0.7358f;

	[HideInInspector]
	public float maxPowerDriveShaft;

	[HideInInspector]
	public float currentPower;

	private float maxPowerKW;

	private float maxPowerAngVel;

	private float maxPowerEngineTorque;

	private float P1;

	private float P2;

	private float P3;

	[HideInInspector]
	public float curveFactor;

	[HideInInspector]
	public float frictionTorque;

	[HideInInspector]
	public float powerMultiplier = 1f;

	[HideInInspector]
	public float externalMultiplier = 1f;

	[HideInInspector]
	public float ratio;

	[HideInInspector]
	public float lastGearRatio;

	[HideInInspector]
	public bool changingGear;

	private bool shiftImmediately;

	private int nextGear;

	private float lockingTorqueImpulse;

	private float max_power;

	[HideInInspector]
	public float drivetrainFraction;

	[HideInInspector]
	public float velo;

	[HideInInspector]
	private bool fuel = true;

	[HideInInspector]
	public float RPMAt130Kmh;

	[HideInInspector]
	public float newRpm;

	public float turboPressureMax;

	public float turbo_engine_capacity_for_3000rpm_start;

	public float EngineCapacity = 1.6f;

	public float actual_boost;

	[HideInInspector]
	public float boost;

	[HideInInspector]
	public float newboost;

	private float turbo_start_rpm;

	private float turbo_end_rpm;

	[HideInInspector]
	public bool in_water;

	[HideInInspector]
	public bool onDyno;

	private float maxTorqueRPM;

	private float maxTorque;

	public enum Transmissions
	{
		RWD,
		FWD,
		AWD,
		XWD
	}
}
