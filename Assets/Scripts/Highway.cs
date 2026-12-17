using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class Highway : MonoBehaviour
{
	private void Start()
	{
		if (UnityEngine.Random.Range(0, 10) > 3)
		{
			ExiAppoDeal exiAppoDeal = (ExiAppoDeal)GameObject.Find("ExiAppodeal").GetComponent(typeof(ExiAppoDeal));
			if (UnityEngine.Random.Range(0, 10) > 2)
			{
				exiAppoDeal.ShowSkippable();
			}
			else
			{
				exiAppoDeal.ShowNonSkippable();
			}
		}
	}

	public void ChangeMode(Highway.HMenuMode newMode)
	{
		if (newMode == Highway.HMenuMode.hmMenu)
		{
			foreach (GameObject gameObject in this.GamePanels)
			{
				gameObject.SetActive(false);
			}
			foreach (GameObject gameObject2 in this.MenuPanels)
			{
				gameObject2.SetActive(true);
			}
		}
		else if (newMode == Highway.HMenuMode.hmGame)
		{
			foreach (GameObject gameObject3 in this.GamePanels)
			{
				gameObject3.SetActive(true);
			}
			foreach (GameObject gameObject4 in this.MenuPanels)
			{
				gameObject4.SetActive(false);
			}
		}
		this.mode = newMode;
	}

	private void Awake()
	{
		this.FactoryMode = ObscuredPrefs.GetBool("FactoryMode", false);
		UISprite component = GameObject.Find("btnAcceleration").GetComponent<UISprite>();
		component.color = Color.red;
		this.factory_mission = ObscuredPrefs.GetInt("FactoryMission", 0);
		this.sky = (TOD_Sky)GameObject.Find("Sky").GetComponent(typeof(TOD_Sky));
		if (this.FactoryMode)
		{
			this.fd = ((GameObject)UnityEngine.Object.Instantiate(Resources.Load("Factory/FactoryDatabase"))).GetComponent<FactoryDatabase>();
			this.fd.gameObject.name = "FactoryDatabase";
			this.fmis = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Factory/FactoryMission" + this.factory_mission.ToString()));
			this.fmis.name = "FactoryMission";
			this.sky.Cycle.Hour = this.fd.missions[this.factory_mission].day_time;
		}
		else
		{
			this.sky.Cycle.Hour = ObscuredPrefs.GetFloat("Hour", 9f);
		}
		this.CameraTransform = GameObject.Find("Cam").transform;
		this.ScreenWidth = (float)Screen.width;
		this.lrp = this.ScreenWidth / 1.5f;
		this.money = ObscuredPrefs.GetInt("money", 0);
		this.UseMirror = ObscuredPrefs.GetInt("mirror", 0);
		int @int = ObscuredPrefs.GetInt("steerbuttons", 0);
		this.steerButtons = (@int == 1);
		this.useHyro = !this.steerButtons;
		string @string = PlayerPrefs.GetString("Lang", "EN");
		if (@string == "EN")
		{
			this.lang = 1;
		}
		else
		{
			this.lang = 0;
		}
		this.IncreaseTraffic = ObscuredPrefs.GetBool("IncreaseTraffic", true);
		string string2 = ObscuredPrefs.GetString("CarName", "Uaz");
		if (this.debug_carload.Length > 0)
		{
			string2 = this.debug_carload;
		}
		if (this.FactoryMode)
		{
			string2 = this.fd.missions[this.factory_mission].car;
		}
		this.car = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(string2, typeof(GameObject)));
		this.car.name = string2;
		this.PlayerTransform = this.car.transform;
		BrakeButton brakeButton = (BrakeButton)GameObject.Find("btnBrake").GetComponent(typeof(BrakeButton));
		AccelButton accelButton = (AccelButton)GameObject.Find("btnAcceleration").GetComponent(typeof(AccelButton));
		IgnitionButton ignitionButton = (IgnitionButton)GameObject.Find("btnIgnition").GetComponent(typeof(IgnitionButton));
		ignitionButton.SetPcar();
		GearButton gearButton = (GearButton)GameObject.Find("btnGearUp").GetComponent(typeof(GearButton));
		gearButton.SetPcar();
		GearButton gearButton2 = (GearButton)GameObject.Find("btnGearDown").GetComponent(typeof(GearButton));
		gearButton2.SetPcar();
		CamSwitchButton camSwitchButton = (CamSwitchButton)GameObject.Find("btnCamera").GetComponent(typeof(CamSwitchButton));
		camSwitchButton.SetPcar();
		this.playerPoint = ObscuredPrefs.GetString("PlayerPoint", "StartPos");
		if (!GameObject.Find(this.playerPoint))
		{
			this.playerPoint = "StartPos";
		}
		if (this.FactoryMode && GameObject.Find("StartPosFactoryMode"))
		{
			this.playerPoint = "StartPosFactoryMode";
		}
		this.car.transform.position = GameObject.Find(this.playerPoint).transform.position;
		this.car.transform.rotation = GameObject.Find(this.playerPoint).transform.rotation;
		this.nav_near_start = this.NearestNavToPoint(this.car.transform.position);
		if (!this.FactoryMode)
		{
			foreach (GameObject gameObject in this.upgButtons)
			{
				UpgradeButton upgradeButton = (UpgradeButton)gameObject.GetComponent(typeof(UpgradeButton));
				upgradeButton.Init();
			}
		}
		if (GameObject.Find("measure"))
		{
			Measure measure = (Measure)GameObject.Find("measure").GetComponent(typeof(Measure));
			measure.Init(this.car);
		}
		this.ax = (AxisCarController)this.car.GetComponent(typeof(AxisCarController));
		if (this.steerButtons)
		{
			SteerButton steerButton = (SteerButton)GameObject.Find("btnLeft").GetComponent(typeof(SteerButton));
			SteerButton steerButton2 = (SteerButton)GameObject.Find("btnRight").GetComponent(typeof(SteerButton));
			steerButton.ac = this.ax;
			steerButton.loaded = true;
			steerButton2.ac = this.ax;
			steerButton2.loaded = true;
		}
		else
		{
			GameObject.Find("btnLeft").SetActive(false);
			GameObject.Find("btnRight").SetActive(false);
		}
		this.ax.useHyro = this.useHyro;
		accelButton.ac = this.ax;
		accelButton.loaded = true;
		brakeButton.ac = this.ax;
		brakeButton.loaded = true;
		this.axl = (Axles)this.car.GetComponent(typeof(Axles));
		if (this.UseMirror == 1)
		{
			this.MirrorCam = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Effects/MirrorCamera"));
			this.MirrorTr = this.MirrorCam.transform;
			this.MirrorTr.parent = this.ax.mirror;
			this.MirrorTr.localPosition = Vector3.zero;
			this.MirrorTr.rotation = this.ax.mirror.rotation;
			this.MirrorTr.GetComponent<Camera>().farClipPlane = GameObject.Find("Cam").GetComponent<Camera>().farClipPlane;
		}
		this.plDt = (Drivetrain)this.car.GetComponent(typeof(Drivetrain));
		ignitionButton.ac = this.ax;
		ignitionButton.loaded = true;
		this.ax.Init();
		this.ax.NeedSwitchView = true;
		this.PlayerCarIsLoaded = true;
		VoyageSettings voyageSettings = (VoyageSettings)GameObject.Find("VoyageSettings").GetComponent(typeof(VoyageSettings));
		voyageSettings.UpdateSettings();
		if (UnityEngine.Random.Range(0f, 10f) > 9f && !this.NO_RAIN_HERE)
		{
			RenderSettings.fog = true;
			RenderSettings.fogDensity = 0.01f;
			RenderSettings.fogMode = FogMode.Exponential;
			UnityEngine.Object.Instantiate(Resources.Load("Effects/Rain", typeof(GameObject)));
			this.sky.Atmosphere.Fogginess = 0.87f;
			this.sky.Clouds.Coverage = 1f;
			this.sky.Clouds.Sharpness = UnityEngine.Random.Range(0f, 0.3f);
			this.sky.Clouds.Attenuation = UnityEngine.Random.Range(0f, 0.2f);
			this.sky.Clouds.Size = UnityEngine.Random.Range(2f, 4f);
			Light[] array2 = UnityEngine.Object.FindObjectsOfType(typeof(Light)) as Light[];
			foreach (Light light in array2)
			{
				light.shadows = LightShadows.None;
			}
		}
		else
		{
			RenderSettings.fog = true;
			RenderSettings.fogDensity = 0.001f;
			RenderSettings.fogMode = FogMode.Exponential;
			this.sky.Atmosphere.Fogginess = UnityEngine.Random.Range(0f, 0.1f);
			this.sky.Clouds.Coverage = UnityEngine.Random.Range(0f, 1f);
			this.sky.Clouds.Sharpness = UnityEngine.Random.Range(0f, 1f);
			this.sky.Clouds.Attenuation = UnityEngine.Random.Range(0.1f, 0.3f);
		}
		this.msg = (UIMessages)GameObject.Find("UI").GetComponent(typeof(UIMessages));
		if (this.FactoryMode)
		{
			this.fmes = (UnityEngine.Object.Instantiate(Resources.Load("GUI/AnchorFactoryMessage")) as GameObject);
			this.fmes.name = "AnchorFactoryMessage";
			UILabel uilabel = (UILabel)GameObject.Find("FactoryMessageLabel").GetComponent(typeof(UILabel));
			if (this.lang == 1)
			{
				uilabel.text = this.fd.missions[this.factory_mission].description_en;
			}
			if (this.lang == 0)
			{
				uilabel.text = this.fd.missions[this.factory_mission].description_ru;
			}
		}
	}

	private void Update()
	{
		if (this.showFps)
		{
			this.fps += 1f;
		}
		if (this.plDt.rpm < 20f)
		{
			if (this.lang == 1)
			{
				this.msg.ShowMessage("Engine stalled", "To start the engine, press a key on the left and on the accelerator");
			}
			else
			{
				this.msg.ShowMessage("Двигатель заглох", "Чтобы завести двигатель нажмите на ключ слева и нажмите на газ");
			}
			this.engineStoppedMsg = true;
		}
		else if (this.plDt.rpm > this.plDt.minRPM && this.engineStoppedMsg)
		{
			this.msg.HideMessage();
			this.engineStoppedMsg = false;
		}
		this.CheckNight();
		this.CheckNightIllum();
	}

	private void FixedUpdate()
	{
		if (this.showFps)
		{
			this.FPSdeltaCheck += Time.deltaTime;
			if (this.FPSdeltaCheck > 1f)
			{
				this.LastFPSTimeCheck = Time.realtimeSinceStartup;
				this.lastFPS = this.fps;
				this.fps = 0f;
				this.FPSdeltaCheck = 0f;
			}
			this.DebugInfoFPS = "FPS:" + this.lastFPS.ToString("00.00");
		}
	}

	private void CheckNightIllum()
	{
		if (this.isNight)
		{
			if (!this.SetNight)
			{
				this.SetNight = true;
				foreach (Material material in this.night_illum)
				{
					material.SetFloat("_EmissionLM", 2f);
				}
			}
		}
		else if (this.SetNight)
		{
			this.SetNight = false;
			foreach (Material material2 in this.night_illum)
			{
				material2.SetFloat("_EmissionLM", 0f);
			}
		}
	}

	private void CheckNight()
	{
		this.isNight = (this.sky.Cycle.Hour < this.DayBegin || this.sky.Cycle.Hour > this.DayEnd);
	}

	public void RestorePlayer()
	{
		if (GameObject.Find("Road1"))
		{
			ExiRoad exiRoad = (ExiRoad)GameObject.Find("Road1").GetComponent(typeof(ExiRoad));
			this.nav_near_dtp = this.NearestNavToPoint(this.car.transform.position);
			int num = Mathf.RoundToInt(Mathf.Sign((float)(this.nav_near_dtp - this.nav_near_start)));
			int num2;
			if (num > 0)
			{
				num2 = Mathf.RoundToInt((float)(exiRoad.ENavs[this.nav_near_dtp].lanesCount / 2)) - 1;
			}
			else
			{
				num2 = Mathf.RoundToInt((float)(exiRoad.ENavs[this.nav_near_dtp].lanesCount / 2));
			}
			this.car.transform.position = exiRoad.ENavs[this.nav_near_dtp].lanes[num2].position + Vector3.up;
			this.car.transform.LookAt(exiRoad.ENavs[this.nav_near_dtp + num].lanes[num2]);
		}
		else
		{
			this.car.transform.position = GameObject.Find("StartPos").transform.position;
			this.car.transform.rotation = GameObject.Find("StartPos").transform.rotation;
		}
	}

	private int NearestNavToPoint(Vector3 point)
	{
		if (!GameObject.Find("Road1"))
		{
			return -10;
		}
		int result = -1;
		ExiRoad exiRoad = (ExiRoad)GameObject.Find("Road1").GetComponent(typeof(ExiRoad));
		float num = 100000f;
		for (int i = 1; i < exiRoad.Navs.Length - 1; i++)
		{
			ExiNav exiNav = exiRoad.ENavs[i];
			bool flag = false;
			foreach (int num2 in exiRoad.ClosedNavs)
			{
				if (i == num2)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				float magnitude = (point - exiNav.gameObject.transform.position).magnitude;
				if (magnitude < num)
				{
					num = magnitude;
					result = i;
				}
			}
		}
		return result;
	}

	public void ShowCompleteFactoryMission()
	{
		this.fmes.SetActive(true);
		UILabel uilabel = (UILabel)GameObject.Find("FactoryMessageLabel").GetComponent(typeof(UILabel));
		if (this.lang == 1)
		{
			uilabel.text = this.fd.missions[this.factory_mission].sucess_en;
		}
		if (this.lang == 0)
		{
			uilabel.text = this.fd.missions[this.factory_mission].sucess_ru;
		}
	}

	public void ShowMissionFailed()
	{
		this.fmes.SetActive(true);
		UILabel uilabel = (UILabel)GameObject.Find("FactoryMessageLabel").GetComponent(typeof(UILabel));
		if (this.lang == 1)
		{
			uilabel.text = this.fd.missions[this.factory_mission].failed_en;
		}
		if (this.lang == 0)
		{
			uilabel.text = this.fd.missions[this.factory_mission].failed_ru;
		}
	}

	public string caption_en;

	public string caption_ru;

	public string text;

	public float north_angle;

	[HideInInspector]
	public GameObject car;

	public Transform PlayerTransform;

	private int cc;

	private string DebugInfoFPS;

	public bool showFps;

	private float FPSdeltaCheck;

	private float LastFPSTimeCheck;

	[HideInInspector]
	public float lastFPS;

	private float fps;

	private float vc;

	public int rowNum;

	private int p;

	public GameObject[] upgButtons;

	public bool useHyro;

	private float nvx;

	private float nvy;

	private float nvz;

	private float start_z;

	private float dir;

	private float vx;

	[HideInInspector]
	public bool isNight;

	public bool IncreaseTraffic;

	public int UseMirror;

	private UISprite IconWheels;

	private UISprite IconGearbox;

	private UISprite IconSuspension;

	private UISprite IconEngine;

	private AxisCarController ax;

	private Axles axl;

	public bool PlayerCarIsLoaded;

	private Gradient ci;

	private GradientColorKey[] cic;

	private GradientAlphaKey[] cia;

	private int cc_cur_wheel_index;

	private float cc_wheel_min_condition;

	private float wheel_min_condition = 1f;

	private int cc_cur_susp_index;

	private float cc_susp_min_condition;

	private float susp_min_condition = 1f;

	private float gearbox_condition = 1f;

	public float SceneZSize = 1000f;

	public float SceneXSize = 1000f;

	private GameObject MirrorCam;

	private Transform MirrorTr;

	[HideInInspector]
	public int lang;

	private bool createLimits;

	public Highway.HMenuMode mode;

	public float modeChangeTime;

	public GameObject[] GamePanels;

	public GameObject[] MenuPanels;

	private float MessageLabelChangeModeTime;

	private float mlt;

	private float lrp;

	private float ScreenWidth;

	private bool ShowMiniMessage;

	private float ShowMiniMessageStartTime;

	public int wasted;

	private Drivetrain plDt;

	public UILabel GearGauge;

	public UISprite TachoGauge;

	public int money = 100000;

	public Highway.CameraMode cameraMode;

	private int w;

	private Transform CameraTransform;

	private Color sfogColor;

	private float sfogStartDistance;

	private float sfogEndDistance;

	private bool sfog;

	public Material[] night_illum;

	private bool SetNight = true;

	public TOD_Sky sky;

	public string[] upgrades;

	public string debug_carload;

	private string playerPoint;

	private UIMessages msg;

	private bool engineStoppedMsg;

	public bool NO_RAIN_HERE;

	private bool steerButtons;

	private int nav_near_start;

	private int nav_near_dtp;

	public bool FactoryMode;

	private int factory_mission;

	private FactoryDatabase fd;

	public GameObject fmis;

	public GameObject fmes;

	public float DayBegin = 6f;

	public float DayEnd = 20f;

	public enum HMenuMode
	{
		hmGame,
		hmMenu,
		hmStaticCam
	}

	public enum CameraMode
	{
		cmRaceBegin,
		cmRace,
		cmRaceComplete
	}
}
