using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class AxisCarController : CarController
{
	private void CalculateP3Position()
	{
	}

	private new void Start()
	{
		this.l = GameObject.Find("Light").GetComponent<Light>();
		this.AccelForce = PlayerPrefs.GetFloat("AccelForce", 1f);
		this.isPlayable = GameObject.Find("highway");
		this.LowPassFilterFactor = this.AccelerometerUpdateInterval / this.LowPassKernelWidthInSeconds;
		base.Start();
		this.sc = (SoundController)base.gameObject.GetComponent(typeof(SoundController));
		this.useHands = ObscuredPrefs.GetInt("hands", -1);
	}

	public void Init()
	{
		this.mode = AxisCarController.CameraMode.InsideCar;
		if (GameObject.Find("highway"))
		{
			this.hw = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		}
		this.dt = (Drivetrain)base.gameObject.GetComponent(typeof(Drivetrain));
		this.sens = ObscuredPrefs.GetFloat("SENS", 1f);
		this.tr = base.gameObject.transform;
		this.SetMeshes(true, true);
		this.SetMeshes(false, false);
		this.SetCarLight(false, false, false);
		this.cam = GameObject.Find("Cam").transform;
		this.camRotator = GameObject.Find("CamRotator").transform;
		this.camPivot = GameObject.Find("CamPivot").transform;
		if (GameObject.Find("highway"))
		{
			this.carcam = GameObject.Find("CarCam").transform;
		}
		this.ha = (hands)this.Hands.GetComponent(typeof(hands));
	}

	private new void Update()
	{
		if (this.isPlayable)
		{
			base.Update();
			this.CameraControl();
		}
		else
		{
			if (this.NeedSwitchView)
			{
				this.SwitchView();
			}
			this.accelKey = false;
			this.brake_pedal = true;
		}
		if (this.left_pressed)
		{
			this.si_left += Time.deltaTime * 0.4f;
			if (this.si_left > 1f)
			{
				this.si_left = 1f;
			}
		}
		else
		{
			this.si_left -= Time.deltaTime;
			if (this.si_left < 0f)
			{
				this.si_left = 0f;
			}
		}
		if (this.right_pressed)
		{
			this.si_right += Time.deltaTime * 0.4f;
			if (this.si_right > 1f)
			{
				this.si_right = 1f;
			}
		}
		else
		{
			this.si_right -= Time.deltaTime;
			if (this.si_right < 0f)
			{
				this.si_right = 0f;
			}
		}
		if (this.mode == AxisCarController.CameraMode.Rotator)
		{
			this.UpdateRotator();
		}
	}

	private new void FixedUpdate()
	{
		base.FixedUpdate();
		if (!this.useHyro)
		{
			if (this.correct_si)
			{
				this.si = Mathf.Lerp(this.si, 0f, this.sens * Time.deltaTime);
			}
		}
	}

	protected override void GetInput(out float throttleInput, out float brakeInput, out float steerInput, out float handbrakeInput, out float clutchInput, out bool startEngineInput, out int targetGear)
	{
		this.GetPlayerInput(out throttleInput, out brakeInput, out steerInput, out handbrakeInput, out clutchInput, out startEngineInput, out targetGear);
	}

	public void SwitchView()
	{
		this.NeedSwitchView = false;
		switch (this.mode)
		{
		case AxisCarController.CameraMode.InsideCar:
			this.SwitchViewTime = Time.timeSinceLevelLoad;
			this.mode = AxisCarController.CameraMode.FlyOutside;
			this.SetMeshes(true, false);
			this.SetMeshes(false, true);
			this.sc.mufflerVolume = this.muffler_vol_out_car;
			if (this.mirror.childCount > 0)
			{
				this.mirror.GetChild(0).gameObject.GetComponent<Camera>().enabled = false;
			}
			break;
		case AxisCarController.CameraMode.Outside:
			this.SwitchViewTime = Time.timeSinceLevelLoad;
			this.SetMeshes(true, false);
			this.SetMeshes(false, true);
			this.mode = AxisCarController.CameraMode.OutSideMoveToRotator;
			this.sc.mufflerVolume = this.muffler_vol_out_car;
			break;
		case AxisCarController.CameraMode.Rotator:
			this.SwitchViewTime = Time.timeSinceLevelLoad;
			this.SetMeshes(true, false);
			this.SetMeshes(false, true);
			this.mode = AxisCarController.CameraMode.FlyInside;
			this.sc.mufflerVolume = this.muffler_vol_out_car;
			break;
		}
		this.UpdateLightFromMode();
	}

	private void CameraControl()
	{
		switch (this.mode)
		{
		case AxisCarController.CameraMode.InsideCar:
			this.cam.transform.position = this.carcam.transform.position;
			this.cam.transform.rotation = this.carcam.transform.rotation;
			break;
		case AxisCarController.CameraMode.FlyOutside:
			if (Time.timeSinceLevelLoad - this.SwitchViewTime > 1f)
			{
				this.SetMeshes(true, false);
				this.SetMeshes(false, true);
				this.Hands.gameObject.SetActive(false);
				this.mode = AxisCarController.CameraMode.Outside;
				this.UpdateLightFromMode();
			}
			this.cam.transform.position = Vector3.Lerp(this.CamP1.transform.position, this.CamP2.transform.position, (Time.timeSinceLevelLoad - this.SwitchViewTime) / 1f);
			this.cam.transform.rotation = Quaternion.Lerp(this.CamP1.transform.rotation, this.CamP2.transform.rotation, (Time.timeSinceLevelLoad - this.SwitchViewTime) / 1f);
			break;
		case AxisCarController.CameraMode.Outside:
			this.cam.transform.position = this.CamP2.transform.position;
			this.cam.transform.rotation = Quaternion.Lerp(this.cam.transform.rotation, this.CamP2.transform.rotation, 0.5f);
			break;
		case AxisCarController.CameraMode.OutSideMoveToRotator:
			this.cam.transform.position = Vector3.Lerp(this.CamP2.transform.position, this.camRotator.transform.position, (Time.timeSinceLevelLoad - this.SwitchViewTime) / 1f);
			this.cam.transform.rotation = Quaternion.Lerp(this.CamP2.transform.rotation, this.camRotator.transform.rotation, (Time.timeSinceLevelLoad - this.SwitchViewTime) / 1f);
			if (Time.timeSinceLevelLoad - this.SwitchViewTime > 1f)
			{
				this.mode = AxisCarController.CameraMode.Rotator;
			}
			break;
		case AxisCarController.CameraMode.Rotator:
			this.cam.transform.position = this.camRotator.transform.position;
			this.cam.transform.rotation = this.camRotator.transform.rotation;
			break;
		case AxisCarController.CameraMode.FlyInside:
			if (Time.timeSinceLevelLoad - this.SwitchViewTime > 1f)
			{
				this.SetMeshes(true, true);
				this.SetMeshes(false, false);
				if (this.useHands == 1 || this.useHands == -1)
				{
					this.Hands.gameObject.SetActive(true);
				}
				this.mode = AxisCarController.CameraMode.InsideCar;
				this.UpdateLightFromMode();
				this.sc.mufflerVolume = this.muffler_vol_in_car;
				if (this.mirror.childCount > 0)
				{
					this.mirror.GetChild(0).gameObject.GetComponent<Camera>().enabled = true;
				}
			}
			this.cam.transform.position = Vector3.Lerp(this.camRotator.transform.position, this.CamP1.transform.position, (Time.timeSinceLevelLoad - this.SwitchViewTime) / 1f);
			this.cam.transform.rotation = Quaternion.Lerp(this.camRotator.transform.rotation, this.CamP1.transform.rotation, (Time.timeSinceLevelLoad - this.SwitchViewTime) / 1f);
			break;
		}
	}

	private void SetMeshes(bool Inside, bool enabled)
	{
		if (Inside)
		{
			foreach (MeshRenderer meshRenderer in this.Inside_meshes)
			{
				meshRenderer.enabled = enabled;
			}
			foreach (GameObject gameObject in this.Inside_Object)
			{
				gameObject.SetActive(enabled);
			}
		}
		else
		{
			foreach (MeshRenderer meshRenderer2 in this.Outside_meshes)
			{
				meshRenderer2.enabled = enabled;
			}
			foreach (GameObject gameObject2 in this.OutSide_Object)
			{
				gameObject2.SetActive(enabled);
				gameObject2.SetActive(enabled);
			}
		}
	}

	private void SwitchLight()
	{
		this.lightMode++;
		if (this.lightMode > 3)
		{
			this.lightMode = 0;
		}
		this.UpdateLightFromMode();
	}

	private void UpdateLightFromMode()
	{
		switch (this.lightMode)
		{
		case 0:
			this.SetCarLight(false, false, false);
			break;
		case 1:
			this.SetCarLight(true, false, false);
			break;
		case 2:
			this.SetCarLight(true, true, false);
			break;
		case 3:
			this.SetCarLight(true, false, true);
			break;
		}
	}

	public void SetCarLight(bool dash, bool near, bool far)
	{
		for (int i = 0; i < this.lightMaterials.Length; i++)
		{
			this.lightMaterials[i].SetFloat("_EmissionLM", (!dash) ? 0f : this.LightMaterialsEmissionK);
		}
		for (int j = 0; j < this.lightMaterials2.Length; j++)
		{
			this.lightMaterials2[j].SetFloat("_EmissionLM", (!dash) ? 0f : this.LightMaterialsEmissionK2);
		}
		for (int k = 0; k < this.lightRenderers.Length; k++)
		{
			this.lightRenderers[k].SetActive(dash);
		}
		this.Spotlight.gameObject.SetActive(near);
		this.SpotlightFar.gameObject.SetActive(far);
		if (this.mode == AxisCarController.CameraMode.InsideCar)
		{
			for (int l = 0; l < this.front_lights.Length; l++)
			{
				this.front_lights[l].SetActive(false);
			}
			for (int m = 0; m < this.back_lights.Length; m++)
			{
				this.back_lights[m].SetActive(false);
			}
		}
		else
		{
			for (int n = 0; n < this.front_lights.Length; n++)
			{
				this.front_lights[n].SetActive(near || far);
			}
			for (int num = 0; num < this.back_lights.Length; num++)
			{
				this.back_lights[num].SetActive(this.brake_pedal);
			}
		}
	}

	protected void GetPlayerInput(out float throttleInput, out float brakeInput, out float steerInput, out float handbrakeInput, out float clutchInput, out bool startEngineInput, out int targetGear)
	{
		targetGear = this.drivetrain.gear;
		if (this.brake_pedal)
		{
			brakeInput = 1f;
		}
		else
		{
			brakeInput = 0f;
		}
		if (this.dt.rpm < this.dt.maxRPM)
		{
			if (this.throttle_pedal)
			{
				throttleInput = this.ThrottleIntputUseLimit(1f);
			}
			else
			{
				throttleInput = 0f;
			}
		}
		else
		{
			throttleInput = 0f;
		}
		if (Application.platform == RuntimePlatform.WindowsEditor)
		{
			this.si = UnityEngine.Input.GetAxisRaw(this.steerAxis) * 0.6f;
			if (throttleInput == 0f)
			{
				if (this.dt.rpm < this.dt.maxRPM)
				{
					throttleInput = this.ThrottleIntputUseLimit(UnityEngine.Input.GetAxis(this.throttleAxis));
				}
				else
				{
					throttleInput = 0f;
				}
			}
			if (UnityEngine.Input.GetKeyUp(KeyCode.UpArrow))
			{
				targetGear++;
			}
			if (UnityEngine.Input.GetKeyUp(KeyCode.DownArrow))
			{
				targetGear--;
			}
			steerInput = this.si * this.steerK * (this.AccelForce * 2f);
			brakeInput = UnityEngine.Input.GetAxis(this.brakeAxis);
		}
		else
		{
			if (this.useHyro)
			{
				this.si = Input.acceleration.x;
				steerInput = this.si * this.steerK * (this.AccelForce * 2f);
			}
			else
			{
				steerInput = (this.si_right - this.si_left) * this.steerK * (this.AccelForce * 2f);
				if (steerInput < -1f)
				{
					steerInput = -1f;
				}
				if (steerInput > 1f)
				{
					steerInput = 1f;
				}
			}
			if (Input.GetButtonDown(this.shiftUpButton))
			{
				targetGear++;
			}
			if (Input.GetButtonDown(this.shiftDownButton))
			{
				targetGear--;
			}
		}
		handbrakeInput = UnityEngine.Input.GetAxisRaw(this.handbrakeAxis);
		clutchInput = UnityEngine.Input.GetAxisRaw(this.clutchAxis);
		startEngineInput = Input.GetButton(this.startEngineButton);
		if (this.gearDelta != 0)
		{
			targetGear = this.drivetrain.gear + this.gearDelta;
			this.gearDelta = 0;
		}
		if (this.NeedSwitchView)
		{
			this.SwitchView();
		}
		if (this.NeedSwitchLight)
		{
			this.NeedSwitchLight = false;
			this.SwitchLight();
		}
		if (this.drivetrain.shifter)
		{
			if (Input.GetButton("reverse"))
			{
				targetGear = 0;
			}
			else if (Input.GetButton("neutral"))
			{
				targetGear = 1;
			}
			else if (Input.GetButton("first"))
			{
				targetGear = 2;
			}
			else if (Input.GetButton("second"))
			{
				targetGear = 3;
			}
			else if (Input.GetButton("third"))
			{
				targetGear = 4;
			}
			else if (Input.GetButton("fourth"))
			{
				targetGear = 5;
			}
			else if (Input.GetButton("fifth"))
			{
				targetGear = 6;
			}
			else if (Input.GetButton("sixth"))
			{
				targetGear = 7;
			}
			else
			{
				targetGear = 1;
			}
		}
	}

	private bool CarIsStuck()
	{
		if (Mathf.Abs(this.desireAccelerate) > 0.1f && this.veloMagnitude < 0.2f)
		{
			this.CarStackTime += Time.deltaTime;
		}
		if (this.veloMagnitude > 7f)
		{
			this.CarStackTime = 0f;
		}
		return this.CarStackTime > 1f;
	}

	public float LimitAbs1(float inAhead)
	{
		if (inAhead < -1f)
		{
			return -1f;
		}
		if (inAhead > -1f)
		{
			return 1f;
		}
		return inAhead;
	}

	public float AngleDir(Vector3 fwd, Vector3 targetDir, Vector3 up)
	{
		Vector3 lhs = Vector3.Cross(fwd, targetDir);
		return Vector3.Dot(lhs, up);
	}

	private void OnCollisionEnter(Collision collision)
	{
	}

	protected bool TargetNear()
	{
		return (this.targetPosition - base.transform.position).magnitude < 2f;
	}

	public void BrakeInput()
	{
		this.CanControl = false;
	}

	public void CheckMufflerVolume()
	{
		if (this.mode == AxisCarController.CameraMode.InsideCar)
		{
			this.sc.mufflerVolume = this.muffler_vol_in_car;
		}
		else
		{
			this.sc.mufflerVolume = this.muffler_vol_out_car;
		}
	}

	public float ThrottleIntputUseLimit(float ThrottleInput)
	{
		if (this.veloLimit <= 0f)
		{
			return ThrottleInput;
		}
		if (this.veloKmh < this.veloLimit)
		{
			return ThrottleInput;
		}
		return 0f;
	}

	private void UpdateRotator()
	{
		if (UnityEngine.Input.GetKey(KeyCode.W))
		{
			this.dy += 0.1f;
		}
		if (UnityEngine.Input.GetKey(KeyCode.S))
		{
			this.dy -= 0.1f;
		}
		if (UnityEngine.Input.GetKey(KeyCode.A))
		{
			this.dx -= 0.1f;
		}
		if (UnityEngine.Input.GetKey(KeyCode.D))
		{
			this.dx += 0.1f;
		}
		foreach (Touch touch in Input.touches)
		{
			if (Mathf.Abs(this.dx) < Mathf.Abs(touch.deltaPosition.x))
			{
				this.dx = touch.deltaPosition.x;
			}
			if (Mathf.Abs(this.dy) < Mathf.Abs(touch.deltaPosition.y))
			{
				this.dy = touch.deltaPosition.y;
			}
		}
		if (Mathf.Abs(this.dx) > 0.001f)
		{
			this.camPivot.Rotate(0f, 7f * this.dx * Time.deltaTime, 0f, Space.World);
		}
		this.y = this.cam.position.y - this.tr.position.y;
		if (this.dy < 0f && this.y < 4f)
		{
			this.camPivot.Rotate(-7f * this.dy * Time.deltaTime, 0f, 0f, Space.Self);
		}
		if (this.dy > 0f && this.y > 1.2f)
		{
			this.camPivot.Rotate(-7f * this.dy * Time.deltaTime, 0f, 0f, Space.Self);
		}
		this.dx *= 1f - Time.deltaTime * 2f;
		this.dy *= 1f - Time.deltaTime * 2f;
	}

	public string throttleAxis = "Throttle";

	public string brakeAxis = "Brake";

	public string steerAxis = "Horizontal";

	public string handbrakeAxis = "Handbrake";

	public string clutchAxis = "Clutch";

	public string shiftUpButton = "ShiftUp";

	public string shiftDownButton = "ShiftDown";

	public string startEngineButton = "StartEngine";

	public Transform Spotlight;

	public Transform SpotlightFar;

	public bool throttle_pedal;

	public bool brake_pedal;

	public int gearDelta;

	public float steerK = 1f;

	public bool useHyro;

	public float si;

	[HideInInspector]
	public float si_left;

	[HideInInspector]
	public float si_right;

	[HideInInspector]
	public bool left_pressed;

	[HideInInspector]
	public bool right_pressed;

	public bool correct_si;

	private float sens;

	private Drivetrain dt;

	public GameObject[] front_lights;

	public GameObject[] back_lights;

	public MeshRenderer[] Inside_meshes;

	public MeshRenderer[] Outside_meshes;

	public GameObject[] Inside_Object;

	public GameObject[] OutSide_Object;

	public bool NeedSwitchView;

	public float SwitchViewTime;

	public bool NeedSwitchLight;

	public AxisCarController.CameraMode mode;

	public Transform CamP1;

	public Transform CamP2;

	private Transform cam;

	private Transform carcam;

	public int lightMode;

	public Material[] lightMaterials;

	public float LightMaterialsEmissionK = 1f;

	public GameObject[] lightRenderers;

	public Material[] lightMaterials2;

	public float LightMaterialsEmissionK2 = 1f;

	public Color c;

	private float agression;

	private float curAngle;

	private Vector3 targetPosition;

	private Vector3 reverseStartPosition;

	private float[] AgressionToPlayer;

	private GameObject[] enemy;

	private int target;

	private float desireRotate;

	private float desireAccelerate;

	private Transform tr;

	public Transform mirror;

	public string Opponent_Name_RU;

	public string Opponent_Name_EN;

	public float Gearbox_Condition;

	public float Engine_Condition;

	public string BreakMessageRU;

	public string BreakMessageEN;

	[HideInInspector]
	public bool breakMessageTranslated;

	private bool CanControl = true;

	private float CarStackTime;

	private float veloMagnitude;

	private Highway hw;

	private float AccelerometerUpdateInterval = 0.0166666675f;

	private float LowPassKernelWidthInSeconds = 1f;

	private float LowPassFilterFactor;

	private Light l;

	private bool isPlayable;

	private SoundController sc;

	[HideInInspector]
	public float muffler_vol_in_car;

	[HideInInspector]
	public float muffler_vol_out_car;

	public float AccelForce;

	public Transform Hands;

	public float veloLimit;

	private BodyColors bc;

	private float dx;

	private float dy;

	private float y;

	private Transform camRotator;

	private Transform camPivot;

	private hands ha;

	private int useHands;

	public enum CameraMode
	{
		InsideCar,
		FlyOutside,
		Outside,
		OutSideMoveToRotator,
		Rotator,
		FlyInside
	}
}
