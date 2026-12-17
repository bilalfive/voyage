using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class VoyageSettings : MonoBehaviour
{
	private void Start()
	{
		this.timeleft = this.updateInterval;
		int @int = ObscuredPrefs.GetInt("autodetail", 1);
		this.mincutdistance = ObscuredPrefs.GetInt("mincutdistance", 200);
		this.autodetail = (@int == 1);
		this.lastUpdateDetailTime = Time.timeSinceLevelLoad;
		this.Sky = (TOD_Sky)GameObject.Find("Sky").GetComponent(typeof(TOD_Sky));
		this.fov = (float)ObscuredPrefs.GetInt("farclip", -1);
		this.default_fov = Camera.main.farClipPlane;
		if (this.fov > 100f)
		{
			Camera.main.farClipPlane = this.fov;
		}
		this.fov = Camera.main.farClipPlane;
	}

	private void Update()
	{
		this.timeleft -= Time.deltaTime;
		this.accum += Time.timeScale / Time.deltaTime;
		this.frames++;
		if ((double)this.timeleft <= 0.0)
		{
			this.fps = this.accum / (float)this.frames;
			this.format = string.Format("{0:F2} FPS", this.fps);
			this.timeleft = this.updateInterval;
			this.accum = 0f;
			this.frames = 0;
		}
		if (this.autodetail)
		{
			this.UpdateDetail();
		}
	}

	private void OnGUI()
	{
		if (this.showFPS)
		{
			Color color = GUI.color;
			if (this.fps < 16f)
			{
				GUI.color = Color.yellow;
			}
			else if (this.fps < 10f)
			{
				GUI.color = Color.red;
			}
			else
			{
				GUI.color = Color.white;
			}
			GUI.Label(new Rect(this.LabelPosition.x, this.LabelPosition.y, 400f, 100f), this.format);
			GUI.color = color;
		}
	}

	public void UpdateSettings()
	{
		int @int = ObscuredPrefs.GetInt("quality", -1);
		if (@int > -1 && QualitySettings.GetQualityLevel() != @int)
		{
			QualitySettings.SetQualityLevel(@int);
		}
		int int2 = ObscuredPrefs.GetInt("farclip", -1);
		if (int2 > -1)
		{
			Camera.main.farClipPlane = (float)int2;
		}
		int int3 = ObscuredPrefs.GetInt("fps", 0);
		this.showFPS = (int3 == 1);
		@int = ObscuredPrefs.GetInt("sky", -1);
		TOD_Sky tod_Sky = (TOD_Sky)GameObject.Find("Sky").GetComponent(typeof(TOD_Sky));
		switch (@int)
		{
		case 0:
			if (GameObject.Find("Clouds"))
			{
				GameObject.Find("Clouds").GetComponent<Renderer>().enabled = false;
			}
			if (GameObject.Find("Billboards"))
			{
				GameObject.Find("Billboards").SetActive(false);
			}
			this.sky_setup = 0;
			break;
		case 1:
			tod_Sky.CloudQuality = TOD_CloudQualityType.Low;
			tod_Sky.MeshQuality = TOD_MeshQualityType.Low;
			break;
		case 2:
			tod_Sky.CloudQuality = TOD_CloudQualityType.Medium;
			tod_Sky.MeshQuality = TOD_MeshQualityType.Medium;
			break;
		case 3:
			tod_Sky.CloudQuality = TOD_CloudQualityType.High;
			tod_Sky.MeshQuality = TOD_MeshQualityType.High;
			break;
		}
		@int = ObscuredPrefs.GetInt("shadows", -1);
		if (@int > -1)
		{
			this.defaultShadows = (@int == 1);
			this.shadows = this.defaultShadows;
			Light[] array = UnityEngine.Object.FindObjectsOfType(typeof(Light)) as Light[];
			foreach (Light light in array)
			{
				if (@int == 0)
				{
					light.shadows = LightShadows.None;
				}
				if (@int == 1)
				{
					light.shadows = LightShadows.Soft;
				}
			}
		}
		@int = ObscuredPrefs.GetInt("clouds", -1);
		if (@int > -1 && GameObject.Find("Clouds"))
		{
			GameObject.Find("Clouds").GetComponent<Renderer>().enabled = this.inttobool(@int);
		}
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "garage")
		{
			Highway highway = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
			AxisCarController axisCarController = (AxisCarController)highway.car.GetComponent(typeof(AxisCarController));
			@int = ObscuredPrefs.GetInt("hands", -1);
			if (axisCarController.Hands)
			{
				if (@int == 0)
				{
					axisCarController.Hands.gameObject.SetActive(false);
				}
				else if (@int == -1 || @int == 1)
				{
					axisCarController.Hands.gameObject.SetActive(true);
				}
			}
		}
	}

	private bool inttobool(int v)
	{
		return v > 0;
	}

	private void UpdateDetail()
	{
		if (Time.timeSinceLevelLoad - this.lastUpdateDetailTime > 3f)
		{
			if (this.fps < 20f)
			{
				this.SetDetailLevel(false);
			}
			if (this.fps > 50f)
			{
				this.SetDetailLevel(true);
			}
			this.lastUpdateDetailTime = Time.timeSinceLevelLoad;
		}
	}

	private void SetDetailLevel(bool boost)
	{
		bool flag = false;
		if (boost)
		{
			TOD_CloudQualityType cloudQuality = this.Sky.CloudQuality;
			if (cloudQuality != TOD_CloudQualityType.Low)
			{
				if (cloudQuality == TOD_CloudQualityType.Medium)
				{
					this.Sky.CloudQuality = TOD_CloudQualityType.High;
					flag = true;
				}
			}
			else
			{
				this.Sky.CloudQuality = TOD_CloudQualityType.Medium;
				flag = true;
			}
			if (!flag && !this.shadows)
			{
				this.turnShadows(true);
				flag = true;
			}
			if (!flag)
			{
				TOD_MeshQualityType meshQuality = this.Sky.MeshQuality;
				if (meshQuality != TOD_MeshQualityType.Low)
				{
					if (meshQuality == TOD_MeshQualityType.Medium)
					{
						this.Sky.MeshQuality = TOD_MeshQualityType.High;
						flag = true;
					}
				}
				else
				{
					this.Sky.MeshQuality = TOD_MeshQualityType.Medium;
					flag = true;
				}
			}
			if (!flag && !RenderSettings.fog)
			{
				RenderSettings.fog = true;
				flag = true;
			}
			if (!flag && this.fov < this.default_fov)
			{
				this.fov += 50f;
				Camera.main.farClipPlane = this.fov;
			}
		}
		else
		{
			TOD_CloudQualityType cloudQuality = this.Sky.CloudQuality;
			if (cloudQuality != TOD_CloudQualityType.Medium)
			{
				if (cloudQuality == TOD_CloudQualityType.High)
				{
					this.Sky.CloudQuality = TOD_CloudQualityType.Medium;
					flag = true;
				}
			}
			else
			{
				this.Sky.CloudQuality = TOD_CloudQualityType.Low;
				flag = true;
			}
			if (!flag && this.shadows)
			{
				this.turnShadows(false);
				flag = true;
			}
			if (!flag)
			{
				TOD_MeshQualityType meshQuality = this.Sky.MeshQuality;
				if (meshQuality != TOD_MeshQualityType.Medium)
				{
					if (meshQuality == TOD_MeshQualityType.High)
					{
						this.Sky.MeshQuality = TOD_MeshQualityType.Medium;
						flag = true;
					}
				}
				else
				{
					this.Sky.MeshQuality = TOD_MeshQualityType.Low;
					flag = true;
				}
			}
			if (!flag && RenderSettings.fog)
			{
				RenderSettings.fog = false;
				flag = true;
			}
			if (!flag && this.fov > (float)this.mincutdistance)
			{
				this.fov -= 100f;
				Camera.main.farClipPlane = this.fov;
			}
		}
	}

	private void turnShadows(bool isOn)
	{
		Light[] array = UnityEngine.Object.FindObjectsOfType(typeof(Light)) as Light[];
		foreach (Light light in array)
		{
			if (!isOn)
			{
				light.shadows = LightShadows.None;
			}
			if (isOn)
			{
				light.shadows = LightShadows.Soft;
			}
		}
		this.shadows = isOn;
	}

	public float updateInterval = 0.5f;

	private float accum;

	private int frames;

	private float timeleft;

	public Vector2 LabelPosition;

	private float fps;

	private string format;

	private bool showFPS;

	private bool autodetail;

	private float lastUpdateDetailTime;

	private int detailLevel;

	private bool defaultShadows;

	private TOD_Sky Sky;

	private float fov;

	private float default_fov;

	private bool shadows = true;

	private int sky_setup = -1;

	private int mincutdistance;
}
