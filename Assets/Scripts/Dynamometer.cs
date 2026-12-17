using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class Dynamometer : MonoBehaviour
{
	private void Awake()
	{
		this.gr_vals = new int[20];
		for (int i = 0; i < 20; i++)
		{
			this.gr_vals[i] = i * 70;
		}
		this.cam = Camera.main.transform;
		this.nm = new int[1100];
		this.ps = new int[1100];
		this.LoadPlayerCar();
		ExiWheelSensor exiWheelSensor = (ExiWheelSensor)GameObject.Find("WheelSensor1").GetComponent(typeof(ExiWheelSensor));
		exiWheelSensor.SetWheel(this.car);
		ExiWheelSensor exiWheelSensor2 = (ExiWheelSensor)GameObject.Find("WheelSensor2").GetComponent(typeof(ExiWheelSensor));
		exiWheelSensor2.SetWheel(this.car);
		ExiWheelSensor exiWheelSensor3 = (ExiWheelSensor)GameObject.Find("WheelSensor3").GetComponent(typeof(ExiWheelSensor));
		exiWheelSensor3.SetWheel(this.car);
		ExiWheelSensor exiWheelSensor4 = (ExiWheelSensor)GameObject.Find("WheelSensor4").GetComponent(typeof(ExiWheelSensor));
		exiWheelSensor4.SetWheel(this.car);
		this.dt = (Drivetrain)this.car.GetComponent(typeof(Drivetrain));
		this.dt.automatic = false;
		this.dt.onDyno = true;
		this.ax = (AxisCarController)this.car.GetComponent(typeof(AxisCarController));
		this.ax.onDyno = true;
		this.dt.canStall = false;
		this.dt.autoClutch = false;
		this.srcTex = (Texture2D)this.screen_material.mainTexture;
	}

	private void Update()
	{
		if (Time.timeSinceLevelLoad > 2f && !this.test_finish)
		{
			if (this.dt.rpm > this.dt.maxRPM || Time.timeSinceLevelLoad > 80f)
			{
				this.dt.throttle = 0f;
				this.test_finish = true;
				this.dt.onDyno = false;
				this.dt.gear = 1;
				this.dt.changingGear = true;
				this.test_finish_time = Time.timeSinceLevelLoad + 4f;
				this.BuildGraph();
				this.SaveMeasuredParams();
			}
			else
			{
				this.dt.gear = 4;
				this.dt.throttle = 1f;
				this.dt.clutch.SetClutchPosition(1f);
				this.nm_cur = Mathf.RoundToInt(this.dt.CalcEngineTorque(1f, this.dt.rpm));
				this.ps_cur = Mathf.RoundToInt(this.dt.rpm * (float)this.nm_cur / 7021.32373f);
				if (this.nm_cur < this.nm_min)
				{
					this.nm_min = this.nm_cur;
				}
				if (this.nm_cur > this.nm_max)
				{
					this.nm_max = this.nm_cur;
					this.nm_max_rpm = Mathf.RoundToInt(this.dt.rpm);
				}
				if (this.ps_cur < this.ps_min)
				{
					this.ps_min = this.ps_cur;
				}
				if (this.ps_cur > this.ps_max)
				{
					this.ps_max = this.ps_cur;
					this.ps_max_rpm = Mathf.RoundToInt(this.dt.rpm);
				}
				this.gr_max_rpm = Mathf.CeilToInt(this.dt.maxRPM / 1000f) * 1000;
				int num = Mathf.RoundToInt(this.dt.rpm / (float)this.gr_max_rpm * 1000f);
				this.nm[num] = this.nm_cur;
				this.ps[num] = this.ps_cur;
			}
		}
		if (this.test_finish && Time.timeSinceLevelLoad - this.test_finish_time < 3f)
		{
			this.cam.position = Vector3.Lerp(this.cam1.position, this.cam2.position, (Time.timeSinceLevelLoad - this.test_finish_time) / 3f);
			this.cam.rotation = Quaternion.Lerp(this.cam1.rotation, this.cam2.rotation, (Time.timeSinceLevelLoad - this.test_finish_time) / 3f);
		}
		else if (this.test_finish && Time.timeSinceLevelLoad - this.test_finish_time >= 3f)
		{
			this.cam.position = this.cam2.position;
			this.cam.rotation = this.cam2.rotation;
		}
	}

	private void LoadPlayerCar()
	{
		this.CarName = ObscuredPrefs.GetString("CarName", "Uaz");
		if (this.car)
		{
			UnityEngine.Object.DestroyImmediate(this.car);
		}
		this.car = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(this.CarName, typeof(GameObject)));
		this.u = (Upgradable)GameObject.Find("Upgradable").GetComponent(typeof(Upgradable));
		this.u.onDyno = true;
		this.car.transform.position = GameObject.Find("CarPos").transform.position;
		this.car.transform.rotation = GameObject.Find("CarPos").transform.rotation;
		Vector3 position = new Vector3(GameObject.Find("CarPos").transform.position.x, 0.35f - GameObject.Find("WheelFL").transform.position.y, GameObject.Find("CarPos").transform.position.z);
		this.car.transform.position = position;
		AxisCarController axisCarController = (AxisCarController)this.car.GetComponent(typeof(AxisCarController));
		axisCarController.Init();
		axisCarController.NeedSwitchView = true;
		this.car.GetComponent<Rigidbody>().isKinematic = true;
	}

	private void BuildGraph()
	{
		Color32 c = new Color32(198, 219, 235, byte.MaxValue);
		Color32[] pixels = this.srcTex.GetPixels32();
		this.destTex = new Texture2D(this.srcTex.width, this.srcTex.height);
		this.destTex.SetPixels32(pixels);
		this.destTex.Apply();
		this.nm_max = Mathf.RoundToInt((float)this.nm_max * 1.25f);
		this.ps_max = Mathf.RoundToInt((float)this.ps_max * 1.25f);
		float from = 0.271f;
		float to = -0.255f;
		int num = 2;
		int num2 = 2;
		for (int i = 0; i < 20; i++)
		{
			if (this.nm_max > this.gr_vals[i])
			{
				num = i + 1;
			}
		}
		for (int j = 0; j < 20; j++)
		{
			if (this.ps_max > this.gr_vals[j])
			{
				num2 = j + 1;
			}
		}
		int num3 = this.gr_vals[num];
		int num4 = this.gr_vals[num2];
		int num5 = num3;
		int num6 = num4;
		for (int k = 1; k < 9; k++)
		{
			TextMesh textMesh = (TextMesh)GameObject.Find("label_NM" + k.ToString()).GetComponent(typeof(TextMesh));
			if (k == 1)
			{
				textMesh.text = this.nm_min.ToString();
			}
			else if (k == 8)
			{
				textMesh.text = num3.ToString();
			}
			else
			{
				textMesh.text = Mathf.RoundToInt((float)((k - 1) * num5 / 7)).ToString();
			}
			TextMesh textMesh2 = (TextMesh)GameObject.Find("label_PS" + k.ToString()).GetComponent(typeof(TextMesh));
			if (k == 1)
			{
				textMesh2.text = this.ps_min.ToString();
			}
			else if (k == 8)
			{
				textMesh2.text = num4.ToString();
			}
			else
			{
				textMesh2.text = Mathf.RoundToInt((float)((k - 1) * num6 / 7)).ToString();
			}
		}
		for (int l = 1; l < 12; l++)
		{
			TextMesh textMesh3 = (TextMesh)GameObject.Find("label_rpm" + l.ToString()).GetComponent(typeof(TextMesh));
			if (l == 1)
			{
				textMesh3.text = "0";
			}
			else if (l == 11)
			{
				textMesh3.text = Mathf.RoundToInt((float)this.gr_max_rpm / 10f).ToString();
			}
			else
			{
				textMesh3.text = Mathf.RoundToInt((float)((l - 1) * 1000)).ToString();
				textMesh3.transform.localPosition = new Vector3(Mathf.Lerp(from, to, (float)(l - 1) * 1000f / (float)this.gr_max_rpm), textMesh3.transform.localPosition.y, textMesh3.transform.localPosition.z);
				for (int m = 66; m < 394; m++)
				{
					this.destTex.SetPixel(Mathf.RoundToInt(Mathf.Lerp(39f, 463f, (float)(l - 1) * 1000f / (float)this.gr_max_rpm)), m, c);
				}
			}
			if ((float)(l * 1000) > (float)this.gr_max_rpm + 1000f)
			{
				textMesh3.transform.gameObject.SetActive(false);
			}
		}
		int num7 = 39;
		int num8 = 0;
		int num9 = 0;
		for (int n = 39; n < 463; n++)
		{
			int num10 = Mathf.RoundToInt(((float)n - 39f) / 424f * 1000f);
			Vector2 vector = this.GraphPlot(num10, this.ps[num10], num4);
			if (vector.y > 67f)
			{
				this.destTex.SetPixel(Mathf.RoundToInt((float)n), Mathf.RoundToInt(vector.y), Color.red);
			}
			Vector2 vector2 = this.GraphPlot(num10, this.nm[num10], num3);
			if (vector2.y > 67f)
			{
				this.destTex.SetPixel(Mathf.RoundToInt((float)n), Mathf.RoundToInt(vector2.y), Color.green);
			}
			if (num7 > 39 && n < 463 && vector2.y > 67f && num9 > 67)
			{
				this.DrawLine(this.destTex, num7, num9, n, Mathf.RoundToInt(vector2.y), Color.green);
			}
			if (num7 > 39 && n < 463 && vector.y > 67f && num8 > 67)
			{
				this.DrawLine(this.destTex, num7, num8, n, Mathf.RoundToInt(vector.y), Color.red);
			}
			num7 = Mathf.RoundToInt((float)n);
			num8 = Mathf.RoundToInt(vector.y);
			num9 = Mathf.RoundToInt(vector2.y);
		}
		TextMesh textMesh4 = (TextMesh)GameObject.Find("Power_caption").GetComponent(typeof(TextMesh));
		textMesh4.text = Mathf.RoundToInt((float)this.ps_max / 1.25f).ToString() + " HP at " + Mathf.RoundToInt((float)this.ps_max_rpm).ToString() + " rpm";
		TextMesh textMesh5 = (TextMesh)GameObject.Find("Torque_caption").GetComponent(typeof(TextMesh));
		textMesh5.text = Mathf.RoundToInt((float)this.nm_max / 1.25f).ToString() + " NM at " + Mathf.RoundToInt((float)this.nm_max_rpm).ToString() + " rpm";
		this.destTex.Apply();
		this.screen_material.mainTexture = this.destTex;
	}

	private Vector2 GraphPlot(int rpm, int value, int max)
	{
		float x = 39f + 424f * (float)rpm / 10000f;
		float num = 66f + 328f * (float)value / (float)max;
		Vector2 result = new Vector2(x, num);
		return result;
	}

	public void RestoreTexture()
	{
		this.screen_material.mainTexture = this.srcTex;
	}

	public void Reload()
	{
		this.RestoreTexture();
		FaderNGUI faderNGUI = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
		faderNGUI.FadeOut("dynamometer");
	}

	public void SaveMeasuredParams()
	{
		ObscuredPrefs.SetInt(this.u.car_name + "_DynoMaxPower", Mathf.RoundToInt((float)this.ps_max / 1.25f));
		ObscuredPrefs.SetInt(this.u.car_name + "_DynoMaxPowerRPM", this.ps_max_rpm);
		ObscuredPrefs.SetInt(this.u.car_name + "_DynoMaxTorque", Mathf.RoundToInt((float)this.nm_max / 1.25f));
		ObscuredPrefs.SetInt(this.u.car_name + "_DynoMaxTorqueRPM", this.nm_max_rpm);
	}

	private void DrawLine(Texture2D tex, int x0, int y0, int x1, int y1, Color col)
	{
		int num = y1 - y0;
		int num2 = x1 - x0;
		int num3;
		if (num < 0)
		{
			num = -num;
			num3 = -1;
		}
		else
		{
			num3 = 1;
		}
		int num4;
		if (num2 < 0)
		{
			num2 = -num2;
			num4 = -1;
		}
		else
		{
			num4 = 1;
		}
		num <<= 1;
		num2 <<= 1;
		tex.SetPixel(x0, y0, col);
		if (num2 > num)
		{
			float num5 = (float)(num - (num2 >> 1));
			while (Mathf.Abs(x0 - x1) > 1)
			{
				if (num5 >= 0f)
				{
					y0 += num3;
					num5 -= (float)num2;
				}
				x0 += num4;
				num5 += (float)num;
				tex.SetPixel(x0, y0, col);
			}
		}
		else
		{
			float num5 = (float)(num2 - (num >> 1));
			while (Mathf.Abs(y0 - y1) > 1)
			{
				if (num5 >= 0f)
				{
					x0 += num4;
					num5 -= (float)num;
				}
				y0 += num3;
				num5 += (float)num2;
				tex.SetPixel(x0, y0, col);
			}
		}
	}

	private GameObject car;

	private Transform cam;

	private Transform camPos;

	private Transform CarStartPos;

	private Transform CamPivot;

	private float dx;

	private float dy;

	private float y;

	private string CarName;

	private Upgradable u;

	private Drivetrain dt;

	private AxisCarController ax;

	private bool test_finish;

	private int[] nm;

	private int[] ps;

	private int nm_cur;

	private int ps_cur;

	private int ps_min;

	private int ps_max = 1;

	private int nm_min;

	private int nm_max = 1;

	private int ps_max_rpm;

	private int nm_max_rpm;

	private int gr_max_rpm;

	public Material screen_material;

	private Texture2D srcTex;

	private Texture2D destTex;

	private float test_finish_time;

	public Transform cam1;

	public Transform cam2;

	public int[] gr_vals;
}
