using System;
using UnityEngine;

public class SoundController : MonoBehaviour
{
	private AudioSource CreateAudioSource(AudioClip clip, bool loop, bool playImmediately, Vector3 position)
	{
		GameObject gameObject = new GameObject("audio");
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = position;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.AddComponent(typeof(AudioSource));
		gameObject.GetComponent<AudioSource>().clip = clip;
		gameObject.GetComponent<AudioSource>().playOnAwake = false;
		if (loop)
		{
			gameObject.GetComponent<AudioSource>().volume = 0f;
			gameObject.GetComponent<AudioSource>().loop = true;
		}
		else
		{
			gameObject.GetComponent<AudioSource>().loop = false;
		}
		if (playImmediately)
		{
			gameObject.GetComponent<AudioSource>().Play();
		}
		return gameObject.GetComponent<AudioSource>();
	}

	private void Start()
	{
		this.carController = base.GetComponent<CarController>();
		this.cardynamics = base.GetComponent<CarDynamics>();
		this.drivetrain = base.GetComponent<Drivetrain>();
		this.physicMaterials = base.GetComponent<PhysicMaterials>();
		this.axles = base.GetComponent<Axles>();
		Vector3 position = Vector3.zero;
		if (this.enginePosition != null)
		{
			position = this.enginePosition.transform.localPosition;
		}
		this.engineDrosselsSource = this.CreateAudioSource(this.engineDrossels, true, true, position);
		this.engineHi4Source = this.CreateAudioSource(this.engineHi4, true, true, position);
		this.engineTurboSource = this.CreateAudioSource(this.engineTurbo, true, true, position);
		this.engineThrottleSource = this.CreateAudioSource(this.engineThrottle, true, true, position);
		this.engineNoThrottleSource = this.CreateAudioSource(this.engineNoThrottle, true, true, position);
		this.transmissionSource = this.CreateAudioSource(this.transmission, true, true, position);
		this.brakeNoiseSource = this.CreateAudioSource(this.brakeNoise, true, true, position);
		this.startEngineSource = this.CreateAudioSource(this.startEngine, true, false, position);
		this.engineHiRPMSource = this.CreateAudioSource(this.engineHiRPM, true, true, position);
		this.startEngineSource.volume = this.startEngineVolume;
		this.startEngineSource.pitch = this.startEnginePitch;
		Array.Resize<AudioSource>(ref this.skidSource, this.axles.allWheels.Length);
		this.i = 0;
		foreach (Wheel wheel in this.axles.allWheels)
		{
			this.skidSource[this.i] = this.CreateAudioSource(this.skid, true, true, wheel.transform.localPosition);
			this.i++;
		}
		this.crashHiSpeedSource = this.CreateAudioSource(this.crashHiSpeed, false, false, Vector3.zero);
		this.crashLowSpeedSource = this.CreateAudioSource(this.crashLowSpeed, false, false, Vector3.zero);
		this.scrapeNoiseSource = this.CreateAudioSource(this.scrapeNoise, false, false, position);
		this.ABSTriggerSource = this.CreateAudioSource(this.ABSTrigger, false, false, position);
		this.ABSTriggerSource.volume = this.ABSTriggerVolume;
		this.shiftTriggerSource = this.CreateAudioSource(this.shiftTrigger, false, false, position);
		this.blowOff1Source = this.CreateAudioSource(this.blowOff1, false, false, position);
		this.blowOff2Source = this.CreateAudioSource(this.blowOff2, false, false, position);
		this.blowOff3Source = this.CreateAudioSource(this.blowOff3, false, false, position);
		this.blowOff4Source = this.CreateAudioSource(this.blowOff4, false, false, position);
		this.blowOff1Source.volume = 0.3f;
		this.blowOff2Source.volume = 0.3f;
		this.blowOff3Source.volume = 0.3f;
		this.blowOff4Source.volume = 0.3f;
		this.shiftTriggerSource.volume = this.shiftTriggerVolume;
		this.windSource = this.CreateAudioSource(this.wind, true, true, position);
		if (this.physicMaterials)
		{
			Array.Resize<AudioSource>(ref this.rollingNoiseSource, this.axles.allWheels.Length);
			this.i = 0;
			foreach (Wheel wheel2 in this.axles.allWheels)
			{
				this.rollingNoiseSource[this.i] = this.CreateAudioSource(this.rollingNoiseGrass, true, false, wheel2.transform.localPosition);
				this.i++;
			}
		}
	}

	private void Update()
	{
		if (this.carController != null)
		{
			if (this.carController.ABSTriggered)
			{
				this.ABSTriggerSource.PlayOneShot(this.ABSTrigger);
			}
			this.brakeNoiseSource.volume = Mathf.Clamp01(this.carController.brake * Mathf.Abs(this.AverageWheelVelo()) * 0.1f) * this.brakeNoiseVolume;
		}
		if (this.drivetrain != null)
		{
			if (this.drivetrain.startEngine && this.drivetrain.rpm < this.drivetrain.minRPM)
			{
				if (!this.startEngineSource.isPlaying)
				{
					this.startEngineSource.Play();
				}
			}
			else
			{
				this.startEngineSource.Stop();
			}
		}
	}

	private float AverageWheelVelo()
	{
		float num = 0f;
		foreach (Wheel wheel in this.axles.allWheels)
		{
			num += wheel.wheelTireVelo;
		}
		return num / (float)this.axles.allWheels.Length;
	}

	private void FixedUpdate()
	{
		if (this.drivetrain != null && this.drivetrain.shiftTriggered)
		{
			this.shiftTriggerSource.PlayOneShot(this.shiftTrigger);
			this.drivetrain.shiftTriggered = false;
			this.drivetrain.soundPlayed = true;
		}
		if (this.drivetrain.blowOffPlay && !this.drivetrain.boffsoundPlayed)
		{
			this.PlayBlowOff();
			this.drivetrain.blowOffPlay = false;
			this.drivetrain.boffsoundPlayed = true;
		}
		if (Application.isEditor)
		{
			if (this.shiftTriggerSource != null)
			{
				this.shiftTriggerSource.volume = this.shiftTriggerVolume;
			}
			if (this.ABSTriggerSource != null)
			{
				this.ABSTriggerSource.volume = this.ABSTriggerVolume;
			}
		}
		if (this.drivetrain)
		{
			float num = Mathf.Clamp01((this.drivetrain.rpm - this.engineStartSoundRPM) / this.drivetrain.maxRPM);
			this.engineNoThrottleSource.volume = Mathf.Clamp01((1f - this.drivetrain.throttle) * this.engineNoThrottleVolume * num);
			this.engineNoThrottleSource.pitch = 0.5f + this.engineNoThrottlePitchFactor * num;
			if (this.hasTurbo)
			{
				this.engineTurboSource.volume = this.engineThrottleSource.volume;
			}
			else
			{
				this.engineTurboSource.volume = 0f;
			}
			if (this.hasDrossels)
			{
				this.engineDrosselsSource.volume = 1.1f * this.engineThrottleSource.volume;
			}
			else
			{
				this.engineDrosselsSource.volume = 0f;
			}
			this.engineDrosselsSource.pitch = 0.5f + this.engineThrottlePitchFactor * num;
			this.engineTurboSource.pitch = 0.5f + 0.5f * this.engineThrottlePitchFactor * num;
			this.engineHi4Source.volume = num * this.hi4volume;
			this.engineHi4Source.pitch = this.engineThrottlePitchFactor * num;
			this.engineHiRPMSource.volume = (this.drivetrain.rpm - this.engineHiRPMSoundStartRPM) / (this.drivetrain.maxRPM - this.engineHiRPMSoundStartRPM) * this.engineHiRPMvolume;
			this.engineHiRPMSource.pitch = this.engineHiRPMPitch * num;
			float num2 = Mathf.Clamp01(this.drivetrain.throttle * this.engineThrottleVolume * num + this.engineThrottleVolume * 0.2f * num);
			if (this.HideEngineSoundOnHigh)
			{
				num2 -= this.engineHiRPMSource.volume;
			}
			this.engineThrottleSource.volume = num2;
			this.engineThrottleSource.pitch = 0.5f + this.engineThrottlePitchFactor * num;
			if (this.muffler)
			{
				this.muffler.volume = this.engineThrottleSource.volume * this.mufflerVolume;
				this.muffler.pitch = this.engineThrottleSource.pitch;
			}
			if (this.drivetrain.clutch != null)
			{
				if (this.drivetrain.clutch.GetClutchPosition() != 0f && this.drivetrain.ratio != 0f)
				{
					float num3 = Mathf.Abs(this.drivetrain.differentialSpeed * 0.01f);
					float num4 = Mathf.Abs(this.drivetrain.ratio / this.drivetrain.lastGearRatio);
					float num5 = this.transmissionVolume;
					if (this.drivetrain.ratio < 0f)
					{
						num5 = this.transmissionVolumeReverse;
					}
					this.transmissionSource.volume = Mathf.Clamp01((num5 - (1f - this.drivetrain.throttle) * num5 * 0.25f) / num4);
					this.transmissionSource.pitch = num3 * this.transmissionSourcePitch * num4;
				}
				else
				{
					this.transmissionSource.volume = 0f;
				}
			}
			if (this.drivetrain.shiftTriggered)
			{
				this.shiftTriggerSource.PlayOneShot(this.shiftTrigger);
				this.drivetrain.shiftTriggered = false;
			}
		}
		if (this.windSource != null)
		{
			this.windSource.volume = Mathf.Clamp01(Mathf.Abs(this.cardynamics.velo * this.cardynamics.velo) * this.windVolume * 0.0002f);
		}
		this.k = 0;
		this.rimScraping = false;
		foreach (Wheel wheel in this.axles.allWheels)
		{
			if (this.skidSource[this.k] != null && !wheel.onDyno)
			{
				this.skidSource[this.k].pitch = this.skidPitchFactor;
				this.skidSource[this.k].volume = Mathf.Clamp(Mathf.Abs(wheel.slipVelo) * 0.00875f, 0f, this.skidVolume);
				if (this.skidSource[this.k].volume <= 0.01f)
				{
					this.skidSource[this.k].volume = 0f;
				}
				if (wheel.rimScraping)
				{
					this.rimScraping = true;
					this.scrapeNoiseSource.volume = Mathf.Clamp01(Mathf.Abs(wheel.angularVelocity) * 0.01f + Mathf.Abs(wheel.slipVelo) * 0.035f) * this.scrapeNoiseVolume;
					this.scrapeNoiseSource.loop = true;
					if (!this.scrapeNoiseSource.isPlaying)
					{
						this.scrapeNoiseSource.Play();
					}
				}
				else
				{
					this.scrapeNoiseSource.loop = false;
				}
				if (this.physicMaterials)
				{
					if (wheel.physicMaterial == this.physicMaterials.track || wheel.physicMaterial == null)
					{
						this.rollingNoiseSource[this.k].volume = 0f;
					}
					else if (wheel.physicMaterial == this.physicMaterials.grass)
					{
						this.rollingNoiseSource[this.k].clip = this.rollingNoiseGrass;
						this.rollingNoiseSource[this.k].volume = Mathf.Clamp01(Mathf.Abs(wheel.angularVelocity) * 0.01f + Mathf.Abs(wheel.slipVelo) * 0.035f);
						if (!this.rollingNoiseSource[this.k].isPlaying)
						{
							this.rollingNoiseSource[this.k].Play();
						}
						if (this.rollingNoiseSource[this.k].volume <= 0.01f || !wheel.onGroundDown)
						{
							this.rollingNoiseSource[this.k].volume = 0f;
						}
						this.skidSource[this.k].volume = 0f;
					}
					else if (wheel.physicMaterial == this.physicMaterials.sand)
					{
						this.rollingNoiseSource[this.k].clip = this.rollingNoiseSand;
						this.rollingNoiseSource[this.k].volume = Mathf.Clamp01(Mathf.Abs(wheel.angularVelocity) * 0.01f + Mathf.Abs(wheel.slipVelo) * 0.035f);
						if (!this.rollingNoiseSource[this.k].isPlaying)
						{
							this.rollingNoiseSource[this.k].Play();
						}
						if (this.rollingNoiseSource[this.k].volume <= 0.01f || !wheel.onGroundDown)
						{
							this.rollingNoiseSource[this.k].volume = 0f;
						}
						this.skidSource[this.k].volume = 0f;
					}
					else if (wheel.physicMaterial == this.physicMaterials.offRoad)
					{
						this.rollingNoiseSource[this.k].clip = this.rollingNoiseOffroad;
						this.rollingNoiseSource[this.k].volume = Mathf.Clamp01(Mathf.Abs(wheel.angularVelocity) * 0.01f + Mathf.Abs(wheel.slipVelo) * 0.035f);
						if (!this.rollingNoiseSource[this.k].isPlaying)
						{
							this.rollingNoiseSource[this.k].Play();
						}
						if (this.rollingNoiseSource[this.k].volume <= 0.01f || !wheel.onGroundDown)
						{
							this.rollingNoiseSource[this.k].volume = 0f;
						}
						this.skidSource[this.k].volume = 0f;
					}
					else if (wheel.physicMaterial == this.physicMaterials.DirtTrack)
					{
						this.rollingNoiseSource[this.k].clip = this.rollingNoiseOffroad;
						this.rollingNoiseSource[this.k].volume = Mathf.Clamp01(Mathf.Abs(wheel.angularVelocity) * 0.005f + Mathf.Abs(wheel.slipVelo) * 0.005f);
						if (!this.rollingNoiseSource[this.k].isPlaying)
						{
							this.rollingNoiseSource[this.k].Play();
						}
						if (this.rollingNoiseSource[this.k].volume <= 0.01f || !wheel.onGroundDown)
						{
							this.rollingNoiseSource[this.k].volume = 0f;
						}
						this.skidSource[this.k].volume = 0f;
					}
				}
			}
			this.k++;
		}
	}

	private void OnCollisionEnter(Collision collInfo)
	{
		if (collInfo.contacts.Length > 0 && collInfo.contacts[0].thisCollider.gameObject.layer != LayerMask.NameToLayer("Wheel"))
		{
			if (this.physicMaterials)
			{
				this.collisionMaterial = collInfo.collider.sharedMaterial;
				if (this.collisionMaterial == this.physicMaterials.offRoad || this.collisionMaterial == this.physicMaterials.DirtTrack)
				{
					this.volumeFactor = 0f;
				}
				else
				{
					this.volumeFactor = Mathf.Clamp01(collInfo.relativeVelocity.magnitude * 0.1f);
					this.volumeFactor *= Mathf.Clamp01(0.3f + Mathf.Abs(Vector3.Dot(collInfo.relativeVelocity.normalized, collInfo.contacts[0].normal)));
				}
			}
			if (this.volumeFactor > 0.9f && !this.crashHiSpeedSource.isPlaying)
			{
				this.crashHiSpeedSource.volume = Mathf.Clamp01(this.volumeFactor * this.crashHighVolume);
				this.crashHiSpeedSource.Play();
			}
			if (!this.crashLowSpeedSource.isPlaying)
			{
				this.crashLowSpeedSource.volume = Mathf.Clamp01(this.volumeFactor * this.crashLowVolume);
				this.crashLowSpeedSource.Play();
			}
			if (!this.scrapeNoiseSource.isPlaying)
			{
				this.scrapeNoiseSource.volume = this.SetScrapeNoiseVolume(collInfo, 1f);
				this.scrapeNoiseSource.loop = false;
				this.scrapeNoiseSource.Play();
			}
		}
	}

	private void OnCollisionExit()
	{
		if (!this.rimScraping)
		{
			this.scrapeNoiseSource.volume = 0f;
			this.scrapeNoiseSource.loop = false;
		}
	}

	private void OnCollisionStay(Collision collInfo)
	{
		this.scrapeNoiseSource.volume = this.SetScrapeNoiseVolume(collInfo, 10f);
		this.scrapeNoiseSource.loop = true;
		if (!this.scrapeNoiseSource.isPlaying)
		{
			this.scrapeNoiseSource.Play();
		}
	}

	private float SetScrapeNoiseVolume(Collision collInfo, float factor = 1f)
	{
		float num = collInfo.relativeVelocity.magnitude / factor;
		float num2 = 0f;
		if (collInfo.contacts.Length > 0)
		{
			num2 = 1f - Mathf.Abs(Vector3.Dot(collInfo.contacts[0].normal, collInfo.relativeVelocity.normalized));
		}
		return Mathf.Clamp01(num * num2 * this.scrapeNoiseVolume);
	}

	private void PlayBlowOff()
	{
		if (Time.timeSinceLevelLoad < this.lastBOffPlayTime + 1f)
		{
			return;
		}
		int num = UnityEngine.Random.Range(1, 4);
		if (num == 1)
		{
			this.blowOff1Source.PlayOneShot(this.blowOff1);
		}
		if (num == 2)
		{
			this.blowOff2Source.PlayOneShot(this.blowOff2);
		}
		if (num == 3)
		{
			this.blowOff3Source.PlayOneShot(this.blowOff3);
		}
		if (num == 4)
		{
			this.blowOff4Source.PlayOneShot(this.blowOff4);
		}
		this.lastBOffPlayTime = Time.timeSinceLevelLoad;
	}

	public bool hasTurbo;

	public bool hasDrossels;

	public bool HideEngineSoundOnHigh;

	public float hi4volume;

	public AudioClip engineDrossels;

	public AudioClip engineHi4;

	public AudioClip engineTurbo;

	public AudioClip engineThrottle;

	public AudioClip engineHiRPM;

	public float engineStartSoundRPM;

	public float engineHiRPMvolume = 1f;

	public float engineHiRPMSoundStartRPM = 1000f;

	public float engineHiRPMPitch = 1f;

	public float engineThrottleVolume = 0.35f;

	public float engineThrottlePitchFactor = 1f;

	public AudioClip engineNoThrottle;

	public float engineNoThrottleVolume = 0.35f;

	public float engineNoThrottlePitchFactor = 1f;

	public AudioClip startEngine;

	public float startEngineVolume = 1f;

	public float startEnginePitch = 1f;

	public GameObject enginePosition;

	public AudioClip transmission;

	public float transmissionVolume = 0.5f;

	public float transmissionVolumeReverse = 0.5f;

	public float transmissionSourcePitch = 1f;

	public AudioClip brakeNoise;

	public float brakeNoiseVolume = 0.2f;

	public AudioClip skid;

	public float skidVolume = 1f;

	public float skidPitchFactor = 1f;

	public AudioClip crashHiSpeed;

	public float crashHighVolume = 0.75f;

	public AudioClip crashLowSpeed;

	public float crashLowVolume = 0.7f;

	public AudioClip scrapeNoise;

	public float scrapeNoiseVolume = 1f;

	public AudioClip ABSTrigger;

	public float ABSTriggerVolume = 0.2f;

	public AudioClip shiftTrigger;

	public float shiftTriggerVolume = 1f;

	public AudioClip wind;

	public float windVolume = 1f;

	public AudioClip rollingNoiseGrass;

	public AudioClip rollingNoiseSand;

	public AudioClip rollingNoiseOffroad;

	public AudioClip blowOff1;

	public AudioClip blowOff2;

	public AudioClip blowOff3;

	public AudioClip blowOff4;

	private AudioSource engineHi4Source;

	private AudioSource engineHiRPMSource;

	private AudioSource engineDrosselsSource;

	private AudioSource engineTurboSource;

	private AudioSource engineThrottleSource;

	private AudioSource engineNoThrottleSource;

	private AudioSource startEngineSource;

	private AudioSource transmissionSource;

	private AudioSource brakeNoiseSource;

	private AudioSource[] skidSource;

	private AudioSource crashHiSpeedSource;

	private AudioSource crashLowSpeedSource;

	private AudioSource scrapeNoiseSource;

	private AudioSource ABSTriggerSource;

	private AudioSource shiftTriggerSource;

	private AudioSource windSource;

	private AudioSource blowOff1Source;

	private AudioSource blowOff2Source;

	private AudioSource blowOff3Source;

	private AudioSource blowOff4Source;

	private AudioSource[] rollingNoiseSource;

	public AudioSource muffler;

	public float mufflerVolume;

	[HideInInspector]
	public CarController carController;

	private CarDynamics cardynamics;

	private Drivetrain drivetrain;

	private PhysicMaterials physicMaterials;

	private Axles axles;

	private bool rimScraping;

	private float volumeFactor;

	private int i;

	private int k;

	private float lastBOffPlayTime;

	private PhysicMaterial collisionMaterial;
}
