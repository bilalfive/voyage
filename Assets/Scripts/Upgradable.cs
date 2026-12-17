using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class Upgradable : MonoBehaviour
{
	public void Start()
	{
		this.SetDashboard();
		this.RememberStartWheelParams();
		this.RememberSuspensionParams();
		this.RememberIntakePos();
		this.LoadUpgrades();
	}

	public void LoadUpgrades()
	{
		float num = this.powa;
		this.lang = PlayerPrefs.GetString("Lang", "RU");
		this.list = string.Empty;
		foreach (GameObject gameObject in this.upgrades)
		{
			int @int = ObscuredPrefs.GetInt(this.car_name + "_" + gameObject.name, 0);
			if (@int == 1 || gameObject.name == this.DebugUpgradeName)
			{
				this.InstallUpgrade(gameObject);
				this.ucount++;
			}
		}
		if (this.ucount == 0)
		{
			if (this.lang == "EN")
			{
				this.list = "full stock";
			}
			if (this.lang == "RU")
			{
				this.list = "полный сток";
			}
		}
		this.DynoMaxPower = ObscuredPrefs.GetInt(this.car_name + "_DynoMaxPower", 0);
		this.DynoMaxPowerRPM = ObscuredPrefs.GetInt(this.car_name + "_DynoMaxPowerRPM", 0);
		this.DynoMaxTorque = ObscuredPrefs.GetInt(this.car_name + "_DynoMaxTorque", 0);
		this.DynoMaxTorqueRPM = ObscuredPrefs.GetInt(this.car_name + "_DynoMaxTorqueRPM", 0);
		float hi4volume = 0.3f * (this.powa - num) / num;
		SoundController soundController = (SoundController)base.transform.root.gameObject.GetComponent(typeof(SoundController));
		soundController.hi4volume = hi4volume;
		Drivetrain drivetrain = (Drivetrain)base.transform.root.gameObject.GetComponent(typeof(Drivetrain));
		drivetrain.LogCurve();
		drivetrain.ShowEngineTorqueToDebug();
		this.loaded = true;
	}

	public void InstallUpgrade(GameObject obj)
	{
		UnityEngine.Debug.Log("InstallUpgrade:" + obj.name);
		Upgrade upgrade = (Upgrade)obj.GetComponent(typeof(Upgrade));
		this.UninstallUpgradesKind(upgrade.kind, obj.name);
		ObscuredPrefs.SetInt(this.car_name + "_" + obj.name, 1);
		ObscuredPrefs.Save();
		if (this.lang == "EN")
		{
			this.list = this.list + "\n" + upgrade.cap_eng;
		}
		if (this.lang == "RU")
		{
			this.list = this.list + "\n" + upgrade.cap_rus;
		}
		this.InstallUpgradeReal(obj);
		if (obj.name.Contains("turbo"))
		{
			this.SetTurbo(true);
		}
		if (obj.name.Contains("dudki"))
		{
			this.SetDrossels(true);
		}
		upgrade.installed = true;
	}

	public void UnistallUpgrade(GameObject obj)
	{
		UnityEngine.Debug.Log("UnistallUpgrade:" + obj.name);
		Upgrade upgrade = (Upgrade)obj.GetComponent(typeof(Upgrade));
		ObscuredPrefs.SetInt(this.car_name + "_" + obj.name, 0);
		ObscuredPrefs.Save();
		this.UninstallUpgradeReal(obj);
		if (obj.name.Contains("turbo"))
		{
			this.SetTurbo(false);
		}
		if (obj.name.Contains("dudki"))
		{
			this.SetDrossels(false);
		}
		upgrade.installed = false;
	}

	private void UninstallUpgradesKind(string kind, string exclude)
	{
		foreach (GameObject gameObject in this.upgrades)
		{
			if (gameObject.name != exclude)
			{
				int @int = ObscuredPrefs.GetInt(this.car_name + "_" + gameObject.name, 0);
				if (@int == 1)
				{
					Upgrade upgrade = (Upgrade)gameObject.GetComponent(typeof(Upgrade));
					if (upgrade.kind == kind)
					{
						this.UnistallUpgrade(gameObject);
					}
				}
			}
		}
	}

	public bool IsInstalled(string upgradeName)
	{
		int @int = ObscuredPrefs.GetInt(this.car_name + "_" + upgradeName, 0);
		return @int == 1;
	}

	private void InstallUpgradeReal(GameObject obj)
	{
		Upgrade upgrade = (Upgrade)obj.GetComponent(typeof(Upgrade));
		Drivetrain drivetrain = (Drivetrain)base.gameObject.transform.root.gameObject.GetComponent(typeof(Drivetrain));
		if (obj.name == "shifter")
		{
			drivetrain.shiftTime /= 5f;
		}
		if (obj.name == "shortgear")
		{
			drivetrain.finalDriveRatio *= 1.25f;
		}
		if (upgrade.kind == "muffler")
		{
			this.InstallMuffler(obj, true);
		}
		if (upgrade.kind == "xenon")
		{
			this.InstallXenon(obj, true);
		}
		if (upgrade.kind == "boost_gauge")
		{
			this.InstallBoostGauge(obj, true);
		}
		if (upgrade.kind == "engine")
		{
			this.InstallEngineUpgrade(obj, true);
		}
		if (upgrade.kind == "lpack")
		{
			this.InstallLPack(obj, true);
		}
		if (upgrade.kind == "ecu")
		{
			this.InstallECU(obj, true);
		}
		if (this.HasVisibleParts(obj))
		{
			this.InstallVisibleParts(obj, true);
		}
		if (this.HasTacho(obj))
		{
			this.InstallTacho(obj, true);
		}
		if (this.HasWheels(obj))
		{
			this.InstallWheels(obj, true);
		}
		if (this.HasSuspension(obj))
		{
			this.InstallSuspension(obj, true);
		}
		if (this.HasTurbo(obj))
		{
			this.InstallTurbo(obj, true);
		}
		if (this.HasUpgradeEngine(obj))
		{
			this.InstallEngineUpgrade(obj, true);
		}
		if (upgrade.kind == "snorkel")
		{
			this.InstallSnorkel(obj, true);
		}
		if (upgrade.deleteList.Length > 0)
		{
			foreach (string b in upgrade.deleteList)
			{
				foreach (GameObject gameObject in this.upgrades)
				{
					if (gameObject.name == b)
					{
						Upgrade upgrade2 = (Upgrade)gameObject.GetComponent(typeof(Upgrade));
						if (upgrade2.installed)
						{
							this.UninstallUpgradeReal(gameObject);
						}
					}
				}
			}
		}
	}

	private void UninstallUpgradeReal(GameObject obj)
	{
		UnityEngine.Debug.Log("UnistallUpgradeReal:" + obj.name);
		Upgrade upgrade = (Upgrade)obj.GetComponent(typeof(Upgrade));
		Drivetrain drivetrain = (Drivetrain)base.gameObject.transform.root.gameObject.GetComponent(typeof(Drivetrain));
		if (obj.name == "shifter")
		{
			drivetrain.shiftTime *= 5f;
		}
		if (obj.name == "shortgear")
		{
			drivetrain.finalDriveRatio /= 1.25f;
		}
		if (upgrade.kind == "muffler")
		{
			this.InstallMuffler(obj, false);
		}
		if (upgrade.kind == "xenon")
		{
			this.InstallXenon(obj, false);
		}
		if (upgrade.kind == "boost_gauge")
		{
			this.InstallBoostGauge(obj, false);
		}
		if (upgrade.kind == "engine")
		{
			this.InstallEngineUpgrade(obj, false);
		}
		if (upgrade.kind == "ecu")
		{
			this.InstallECU(obj, false);
		}
		if (upgrade.kind == "lpack")
		{
			this.InstallLPack(obj, false);
		}
		if (upgrade.kind == "snorkel")
		{
			this.InstallSnorkel(obj, false);
		}
		if (this.HasVisibleParts(obj))
		{
			this.InstallVisibleParts(obj, false);
		}
		if (this.HasTacho(obj))
		{
			this.InstallTacho(obj, false);
		}
		if (this.HasWheels(obj))
		{
			this.InstallWheels(obj, false);
		}
		if (this.HasSuspension(obj))
		{
			this.InstallSuspension(obj, false);
		}
		if (this.HasTurbo(obj))
		{
			this.InstallTurbo(obj, false);
		}
		if (this.HasUpgradeEngine(obj))
		{
			this.InstallEngineUpgrade(obj, false);
		}
	}

	private void SetTurbo(bool turbo)
	{
		SoundController soundController = (SoundController)base.transform.root.gameObject.GetComponent(typeof(SoundController));
		soundController.hasTurbo = turbo;
	}

	private void SetDrossels(bool drossels)
	{
		SoundController soundController = (SoundController)base.transform.root.gameObject.GetComponent(typeof(SoundController));
		soundController.hasDrossels = drossels;
	}

	private void InstallVisibleParts(GameObject obj, bool bShow)
	{
		if (obj.GetComponent(typeof(UpgradeVisibleParts)))
		{
			UpgradeVisibleParts upgradeVisibleParts = (UpgradeVisibleParts)obj.GetComponent(typeof(UpgradeVisibleParts));
			foreach (Transform transform in upgradeVisibleParts.visibleParts)
			{
				transform.gameObject.SetActive(bShow);
			}
			foreach (Transform transform2 in upgradeVisibleParts.hiddenParts)
			{
				transform2.gameObject.SetActive(!bShow);
			}
		}
	}

	private void InstallECU(GameObject obj, bool bSetup)
	{
		Upgrade upgrade = (Upgrade)obj.GetComponent(typeof(Upgrade));
		Drivetrain drivetrain = (Drivetrain)base.gameObject.transform.root.gameObject.GetComponent(typeof(Drivetrain));
		AxisCarController axisCarController = (AxisCarController)base.gameObject.transform.root.gameObject.GetComponent(typeof(AxisCarController));
		UpgradeECU upgradeECU = (UpgradeECU)obj.GetComponent(typeof(UpgradeECU));
		if (bSetup)
		{
			drivetrain.turboPressureMax *= upgradeECU.boost_factor;
			axisCarController.veloLimit = upgradeECU.new_velo_limit_kmh;
		}
		else
		{
			drivetrain.turboPressureMax /= upgradeECU.boost_factor;
			axisCarController.veloLimit = upgradeECU.default_limit_kmh;
		}
	}

	private void InstallTacho(GameObject obj, bool bSetup)
	{
		if (obj.GetComponent(typeof(UpgradeTacho)))
		{
			UpgradeTacho upgradeTacho = (UpgradeTacho)obj.GetComponent(typeof(UpgradeTacho));
			if (bSetup)
			{
				this.ds.tachoMeterNeedleOnBoard2 = upgradeTacho.tacho_needle.gameObject.transform;
				this.ds.RPMFactor2 = upgradeTacho.RPMFactor;
				this.ds.tachoMeterNeedleAngle2 = upgradeTacho.tacho_needle_start_angle;
			}
			else
			{
				this.ds.tachoMeterNeedleOnBoard2 = null;
				this.ds.RPMFactor2 = 0f;
				this.ds.tachoMeterNeedleAngle2 = 0f;
			}
		}
	}

	private void InstallWheels(GameObject obj, bool bSetup)
	{
		if (bSetup)
		{
			foreach (Transform transform in this.standardWheels)
			{
				transform.gameObject.SetActive(false);
			}
			if (obj.GetComponent(typeof(UpgradeWheels)))
			{
				UpgradeWheels upgradeWheels = (UpgradeWheels)obj.GetComponent(typeof(UpgradeWheels));
				foreach (Transform transform2 in upgradeWheels.upgWheels)
				{
					if (transform2.gameObject.transform.parent.Find("dyno_support"))
					{
						transform2.gameObject.SetActive(false);
					}
					else
					{
						transform2.gameObject.SetActive(true);
					}
				}
				Axles axles = (Axles)base.gameObject.transform.root.GetComponent(typeof(Axles));
				axles.frontAxle.tires = upgradeWheels.tiresFront;
				axles.rearAxle.tires = upgradeWheels.tiresRear;
				foreach (Wheel wheel in axles.allWheels)
				{
					this.SetWheelParams(wheel, upgradeWheels);
				}
				axles.SetWheels();
				axles.frontAxle.suspensionTravel = this.susp_travel;
				axles.rearAxle.suspensionTravel = this.susp_travel;
				axles.frontAxle.forwardGripFactor = upgradeWheels.forwardGripFactor;
				axles.frontAxle.sidewaysGripFactor = upgradeWheels.sidewaysGripFactor;
				axles.rearAxle.forwardGripFactor = upgradeWheels.forwardGripFactor;
				axles.rearAxle.sidewaysGripFactor = upgradeWheels.sidewaysGripFactor;
			}
		}
		else
		{
			foreach (Transform transform3 in this.standardWheels)
			{
				transform3.gameObject.SetActive(true);
			}
			UpgradeWheels upgradeWheels2 = (UpgradeWheels)obj.GetComponent(typeof(UpgradeWheels));
			foreach (Transform transform4 in upgradeWheels2.upgWheels)
			{
				transform4.gameObject.SetActive(false);
			}
			Axles axles2 = (Axles)base.gameObject.transform.root.GetComponent(typeof(Axles));
			axles2.frontAxle.tires = this.start_tiresFront;
			axles2.rearAxle.tires = this.start_tiresRear;
			float num = 0f;
			int num2 = 0;
			foreach (Wheel wheel2 in axles2.allWheels)
			{
				wheel2.mass = this.wheel_mass;
				wheel2.radius = this.wheel_radius;
				wheel2.rimRadius = this.wheel_rim_radius;
				wheel2.width = this.wheel_width;
				if (this.onDyno)
				{
					wheel2.model = wheel2.gameObject.transform.Find("dyno_support").gameObject;
				}
				else
				{
					wheel2.model = this.standardWheels[num2].gameObject;
					num2++;
				}
				num = 2f * (wheel2.radius - this.wheel_radius);
				wheel2.UpdateModelTransform();
			}
			axles2.frontAxle.tires = this.start_tiresFront;
			axles2.rearAxle.tires = this.start_tiresRear;
			axles2.frontAxle.suspensionTravel = this.susp_travel + num;
			axles2.rearAxle.suspensionTravel = this.susp_travel + num;
			axles2.frontAxle.forwardGripFactor = this.defForwardGripFactor;
			axles2.frontAxle.sidewaysGripFactor = this.defSidewaysGripFactor;
			axles2.rearAxle.forwardGripFactor = this.defForwardGripFactor;
			axles2.rearAxle.sidewaysGripFactor = this.defSidewaysGripFactor;
			axles2.SetWheels();
		}
	}

	private void InstallLPack(GameObject obj, bool bSetup)
	{
		UpgradeLPack upgradeLPack = (UpgradeLPack)obj.GetComponent(typeof(UpgradeLPack));
		Drivetrain drivetrain = (Drivetrain)base.gameObject.transform.root.gameObject.GetComponent(typeof(Drivetrain));
		if (bSetup)
		{
			drivetrain.engineInertia *= upgradeLPack.k_engine_enercia;
			drivetrain.maxRPM *= upgradeLPack.k_max_rpm;
		}
		else
		{
			drivetrain.engineInertia /= upgradeLPack.k_engine_enercia;
			drivetrain.maxRPM /= upgradeLPack.k_max_rpm;
		}
	}

	private void InstallEngineUpgrade(GameObject obj, bool bSetup)
	{
		UpgradeEngine upgradeEngine = (UpgradeEngine)obj.GetComponent(typeof(UpgradeEngine));
		Drivetrain drivetrain = (Drivetrain)base.gameObject.transform.root.gameObject.GetComponent(typeof(Drivetrain));
		if (bSetup)
		{
			drivetrain.EngineCapacity *= upgradeEngine.capacity_k;
		}
		else
		{
			drivetrain.EngineCapacity /= upgradeEngine.capacity_k;
		}
		for (int i = 0; i < drivetrain.perfomance.Length; i++)
		{
			float num = 100f * drivetrain.perfomance[i].x / drivetrain.maxRPM;
			for (int j = 0; j < upgradeEngine.perfomance_k.Length - 1; j++)
			{
				if (upgradeEngine.perfomance_k[j].z < num && num < upgradeEngine.perfomance_k[j + 1].z)
				{
					float t = (num - upgradeEngine.perfomance_k[j].z) / (upgradeEngine.perfomance_k[j + 1].z - upgradeEngine.perfomance_k[j].z);
					float x = Mathf.Lerp(upgradeEngine.perfomance_k[j].x, upgradeEngine.perfomance_k[j + 1].x, t);
					float y = Mathf.Lerp(upgradeEngine.perfomance_k[j].y, upgradeEngine.perfomance_k[j + 1].y, t);
					Vector2 vector = new Vector2(x, y);
					if (bSetup)
					{
						drivetrain.perfomance[i] = new Vector2(drivetrain.perfomance[i].x * vector.x, drivetrain.perfomance[i].y * vector.y);
					}
					else
					{
						drivetrain.perfomance[i] = new Vector2(drivetrain.perfomance[i].x / vector.x, drivetrain.perfomance[i].y / vector.y);
					}
				}
			}
		}
		if (bSetup)
		{
			drivetrain.maxRPM *= upgradeEngine.k_max_rpm;
		}
		else
		{
			drivetrain.maxRPM /= upgradeEngine.k_max_rpm;
		}
	}

	private void InstallMuffler(GameObject obj, bool bSetup)
	{
		SoundController soundController = (SoundController)base.transform.root.gameObject.GetComponent(typeof(SoundController));
		UpgradeMuffler upgradeMuffler = (UpgradeMuffler)obj.GetComponent(typeof(UpgradeMuffler));
		if (bSetup)
		{
			soundController.muffler = upgradeMuffler.sound.GetComponent<AudioSource>();
			soundController.mufflerVolume = upgradeMuffler.sound_volume;
			soundController.muffler.Play();
			this.ac.muffler_vol_out_car = upgradeMuffler.sound_volume;
			this.ac.muffler_vol_in_car = upgradeMuffler.sound_volume / 2f;
		}
		else
		{
			soundController.muffler.Stop();
			soundController.muffler = null;
			soundController.mufflerVolume = 0f;
		}
		this.ac.CheckMufflerVolume();
	}

	private void InstallSuspension(GameObject obj, bool bSetup)
	{
		Axles axles = (Axles)base.gameObject.transform.root.GetComponent(typeof(Axles));
		UpgradeSuspension upgradeSuspension = (UpgradeSuspension)obj.GetComponent(typeof(UpgradeSuspension));
		CarDynamics carDynamics = (CarDynamics)base.gameObject.transform.root.GetComponent(typeof(CarDynamics));
		if (bSetup)
		{
			axles.frontAxle.suspensionRate = upgradeSuspension.suspension_rate;
			axles.rearAxle.suspensionRate = upgradeSuspension.suspension_rate;
			axles.frontAxle.suspensionTravel = upgradeSuspension.suspension_travel;
			axles.rearAxle.suspensionTravel = upgradeSuspension.suspension_travel;
			axles.frontAxle.fastBumpFactor = upgradeSuspension.fast_bump_factor;
			axles.rearAxle.fastBumpFactor = upgradeSuspension.fast_bump_factor;
			axles.frontAxle.fastReboundFactor = upgradeSuspension.fast_rebound_factor;
			axles.rearAxle.fastReboundFactor = upgradeSuspension.fast_rebound_factor;
			axles.frontAxle.bumpRate = upgradeSuspension.bump_rate;
			axles.rearAxle.bumpRate = upgradeSuspension.bump_rate;
			axles.frontAxle.reboundRate = upgradeSuspension.rebound_rate;
			axles.rearAxle.reboundRate = upgradeSuspension.rebound_rate;
			foreach (Wheel wheel in axles.allWheels)
			{
				if (wheel.gameObject.name.Contains("WheelF"))
				{
					wheel.gameObject.transform.Translate(-Mathf.Sign(wheel.gameObject.transform.localPosition.x) * upgradeSuspension.delta_forward_wheel_position_dx, upgradeSuspension.delta_wheel_position, 0f);
				}
				else
				{
					wheel.gameObject.transform.Translate(-Mathf.Sign(wheel.gameObject.transform.localPosition.x) * upgradeSuspension.delta_rear_wheel_position_dx, upgradeSuspension.delta_wheel_position, 0f);
				}
			}
		}
		else
		{
			axles.frontAxle.suspensionRate = this.suspension_rate;
			axles.rearAxle.suspensionRate = this.suspension_rate;
			axles.frontAxle.suspensionTravel = this.susp_travel;
			axles.rearAxle.suspensionTravel = this.susp_travel;
			axles.frontAxle.fastBumpFactor = this.fast_bump_factor;
			axles.rearAxle.fastBumpFactor = this.fast_bump_factor;
			axles.frontAxle.fastReboundFactor = this.fast_rebound_factor;
			axles.rearAxle.fastReboundFactor = this.fast_rebound_factor;
			axles.frontAxle.bumpRate = this.bump_rate;
			axles.rearAxle.bumpRate = this.bump_rate;
			axles.frontAxle.reboundRate = this.rebound_rate;
			axles.rearAxle.reboundRate = this.rebound_rate;
			foreach (Wheel wheel2 in axles.allWheels)
			{
				if (wheel2.gameObject.name.Contains("WheelF"))
				{
					wheel2.gameObject.transform.Translate(Mathf.Sign(wheel2.gameObject.transform.localPosition.x) * upgradeSuspension.delta_forward_wheel_position_dx, -upgradeSuspension.delta_wheel_position, 0f);
				}
				else
				{
					wheel2.gameObject.transform.Translate(Mathf.Sign(wheel2.gameObject.transform.localPosition.x) * upgradeSuspension.delta_rear_wheel_position_dx, -upgradeSuspension.delta_wheel_position, 0f);
				}
			}
		}
		carDynamics.SetWheelsParams();
	}

	private void InstallBoostGauge(GameObject obj, bool bSetup)
	{
		if (bSetup)
		{
			UpgradeBoostGauge upgradeBoostGauge = (UpgradeBoostGauge)obj.GetComponent(typeof(UpgradeBoostGauge));
			this.ds.boost_gauge_arrow = upgradeBoostGauge.boost_arrow.gameObject.transform;
			this.ds.boost_gauge_arrow_start = upgradeBoostGauge.start_angle_boost_arrow;
			this.ds.boost_gauge_factor = upgradeBoostGauge.boost_arrow_factor;
		}
		else
		{
			this.ds.boost_gauge_arrow = null;
		}
	}

	private void InstallTurbo(GameObject obj, bool bSetup)
	{
		Drivetrain drivetrain = (Drivetrain)base.gameObject.transform.root.gameObject.GetComponent(typeof(Drivetrain));
		UpgradeTurbo upgradeTurbo = (UpgradeTurbo)obj.GetComponent(typeof(UpgradeTurbo));
		if (bSetup)
		{
			drivetrain.turboPressureMax = upgradeTurbo.maxPressure;
			drivetrain.turbo_engine_capacity_for_3000rpm_start = upgradeTurbo.engine_capacity_for_3000rpm_start;
		}
		else
		{
			drivetrain.turboPressureMax = 0f;
			drivetrain.turbo_engine_capacity_for_3000rpm_start = 0f;
		}
	}

	private void InstallXenon(GameObject obj, bool bSetup)
	{
		UpgradeXenon upgradeXenon = (UpgradeXenon)obj.GetComponent(typeof(UpgradeXenon));
		if (bSetup)
		{
			this.ac.Spotlight.gameObject.GetComponent<Light>().intensity = upgradeXenon.XenonBrightness;
			this.ac.Spotlight.gameObject.GetComponent<Light>().color = upgradeXenon.XenonColor;
			this.ac.SpotlightFar.gameObject.GetComponent<Light>().intensity = upgradeXenon.XenonBrightness;
			this.ac.SpotlightFar.gameObject.GetComponent<Light>().color = upgradeXenon.XenonColor;
		}
		else
		{
			this.ac.Spotlight.gameObject.GetComponent<Light>().intensity = this.light_near_intensity;
			this.ac.Spotlight.gameObject.GetComponent<Light>().color = this.light_near_color;
			this.ac.SpotlightFar.gameObject.GetComponent<Light>().intensity = this.light_far_intensity;
			this.ac.SpotlightFar.gameObject.GetComponent<Light>().color = this.light_far_color;
		}
	}

	private void InstallSnorkel(GameObject obj, bool bSetup)
	{
		if (bSetup)
		{
			base.gameObject.transform.root.Find("Intake").transform.localPosition = base.gameObject.transform.root.Find("SnorkelIntake").transform.localPosition;
		}
		else
		{
			base.gameObject.transform.root.Find("Intake").transform.localPosition = this.IntakeLocalPos;
		}
	}

	private bool HasVisibleParts(GameObject obj)
	{
		return obj.GetComponent(typeof(UpgradeVisibleParts));
	}

	private bool HasTacho(GameObject obj)
	{
		return obj.GetComponent(typeof(UpgradeTacho));
	}

	private bool HasWheels(GameObject obj)
	{
		return obj.GetComponent(typeof(UpgradeWheels));
	}

	private bool HasSuspension(GameObject obj)
	{
		return obj.GetComponent(typeof(UpgradeSuspension));
	}

	private bool HasTurbo(GameObject obj)
	{
		return obj.GetComponent(typeof(UpgradeTurbo));
	}

	private bool HasUpgradeEngine(GameObject obj)
	{
		return obj.GetComponent(typeof(UpgradeEngine));
	}

	private bool HasLPack(GameObject obj)
	{
		return obj.GetComponent(typeof(UpgradeLPack));
	}

	private void SetWheelParams(Wheel wheel, UpgradeWheels uw)
	{
		wheel.rimRadius = uw.rim_radius;
		wheel.radius = uw.radius;
		wheel.mass = uw.wheel_mass;
		wheel.width = uw.wheel_width;
		if (this.onDyno)
		{
			if (wheel.gameObject.transform.Find("dyno_support"))
			{
				wheel.model = wheel.gameObject.transform.Find("dyno_support").gameObject;
			}
		}
		else
		{
			wheel.model = wheel.gameObject.transform.Find(uw.upgWheels[0].gameObject.name).gameObject;
		}
		wheel.UpdateModelTransform();
	}

	private void SetDashboard()
	{
		this.ds = (DashBoard)base.transform.root.Find("DashBoard").GetComponent(typeof(DashBoard));
		this.start_tacho_angle = this.ds.tachoMeterNeedleAngle;
		this.start_tacho_k = this.ds.RPMFactor;
		this.start_tacho_needle = this.ds.tachoMeterNeedleOnBoard;
		this.ac = (AxisCarController)base.gameObject.transform.root.GetComponent(typeof(AxisCarController));
	}

	private void RememberStartWheelParams()
	{
		Axles axles = (Axles)base.gameObject.transform.root.GetComponent(typeof(Axles));
		this.wheel_mass = axles.allWheels[0].mass;
		this.wheel_radius = axles.allWheels[0].radius;
		this.wheel_rim_radius = axles.allWheels[0].rimRadius;
		this.wheel_width = axles.allWheels[0].width;
		this.start_tiresFront = axles.frontAxle.tires;
		this.start_tiresRear = axles.rearAxle.tires;
		this.susp_travel = axles.frontAxle.suspensionTravel;
		this.defForwardGripFactor = axles.frontAxle.forwardGripFactor;
		this.defSidewaysGripFactor = axles.frontAxle.sidewaysGripFactor;
	}

	private void RememberSuspensionParams()
	{
		Axles axles = (Axles)base.gameObject.transform.root.GetComponent(typeof(Axles));
		this.susp_travel = axles.frontAxle.suspensionTravel;
		this.suspension_rate = axles.frontAxle.suspensionRate;
		this.bump_rate = axles.frontAxle.bumpRate;
		this.fast_rebound_factor = axles.frontAxle.fastReboundFactor;
		this.fast_bump_factor = axles.frontAxle.fastBumpFactor;
		this.rebound_rate = axles.frontAxle.reboundRate;
	}

	private void RememberLightParameters()
	{
		this.light_near_intensity = this.ac.Spotlight.gameObject.GetComponent<Light>().intensity;
		this.light_near_color = this.ac.Spotlight.gameObject.GetComponent<Light>().color;
		this.light_far_intensity = this.ac.SpotlightFar.gameObject.GetComponent<Light>().intensity;
		this.light_far_color = this.ac.SpotlightFar.gameObject.GetComponent<Light>().color;
	}

	private void RememberIntakePos()
	{
		this.IntakeLocalPos = base.gameObject.transform.root.Find("Intake").transform.localPosition;
	}

	public void SetDynoStatusNotMeasured()
	{
		ObscuredPrefs.SetInt(this.car_name + "_DynoMaxPower", -1);
		ObscuredPrefs.SetInt(this.car_name + "_DynoMaxPowerRPM", -1);
		ObscuredPrefs.SetInt(this.car_name + "_DynoMaxTorque", -1);
		ObscuredPrefs.SetInt(this.car_name + "_DynoMaxTorqueRPM", -1);
	}

	public string car_name;

	public float powa;

	public float powa_rpm;

	public float moment;

	public float moment_rpm;

	public float max_rpm;

	public GameObject[] upgrades;

	public string list;

	private string lang;

	private int ucount;

	private float start_tacho_angle;

	private float start_tacho_k;

	private GameObject start_tacho_needle;

	private DashBoard ds;

	public string DebugUpgradeName;

	public Transform[] standardWheels;

	public float defForwardGripFactor;

	public float defSidewaysGripFactor;

	public float wheel_radius;

	public float wheel_rim_radius;

	public float wheel_width;

	public float wheel_mass;

	public CarDynamics.Tires start_tiresFront;

	public CarDynamics.Tires start_tiresRear;

	public float susp_travel;

	private AxisCarController ac;

	private float suspension_travel;

	private float suspension_rate;

	private float bump_rate;

	private float rebound_rate;

	private float fast_bump_factor;

	private float fast_rebound_factor;

	private float light_near_intensity;

	private float light_far_intensity;

	private Color light_near_color;

	private Color light_far_color;

	private Vector3 IntakeLocalPos;

	[HideInInspector]
	public bool loaded;

	[HideInInspector]
	public bool onDyno;

	[HideInInspector]
	public int DynoMaxPower;

	[HideInInspector]
	public int DynoMaxPowerRPM;

	[HideInInspector]
	public int DynoMaxTorque;

	[HideInInspector]
	public int DynoMaxTorqueRPM;
}
