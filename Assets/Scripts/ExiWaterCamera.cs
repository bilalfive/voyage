using System;
using UnityEngine;

public class ExiWaterCamera : MonoBehaviour
{
	private void Awake()
	{
		this.dt = (Drivetrain)base.gameObject.transform.root.GetComponent(typeof(Drivetrain));
		this.pos = base.gameObject.transform;
		this.was = GameObject.FindGameObjectsWithTag("water");
		this.wd = new WaterDescription[this.was.Length];
		int num = 0;
		this.sky = (TOD_Sky)GameObject.Find("Sky").GetComponent(typeof(TOD_Sky));
		foreach (GameObject gameObject in this.was)
		{
			this.wd[num] = (WaterDescription)gameObject.GetComponent(typeof(WaterDescription));
			num++;
		}
		this.CamBackColor = GetComponent<Camera>().backgroundColor;
	}

	private void Update()
	{
		this.cc++;
		if (this.cc >= this.was.Length)
		{
			this.cc = 0;
			this.SwitchWater(this.was_in_water);
			this.was_in_water = false;
		}
		if (this.PointInOABB(this.pos.position, (BoxCollider)this.was[this.cc].GetComponent<Collider>()))
		{
			this.was_in_water = true;
			UnityEngine.Debug.Log("camera in water");
			this.waterColor = this.wd[this.cc].color;
			this.fog_density = this.wd[this.cc].fog_density;
			if (this.wd[this.cc].water_in)
			{
				this.wd[this.cc].water_in.position = new Vector3(this.pos.position.x, this.wd[this.cc].water_in.position.y, this.pos.position.z);
			}
		}
	}

	private bool PointInOABB(Vector3 point, BoxCollider box)
	{
		point = box.transform.InverseTransformPoint(point) - box.center;
		float num = box.size.x * 0.5f;
		float num2 = box.size.y * 0.5f;
		float num3 = box.size.z * 0.5f;
		return point.x < num && point.x > -num && point.y < num2 && point.y > -num2 && point.z < num3 && point.z > -num3;
	}

	private void SwitchWater(bool InWater)
	{
		if (this.CamInWater != InWater)
		{
			if (InWater)
			{
				this.sky.cameraIsUnderwater = true;
				this.sky.gameObject.transform.Find("Billboards").gameObject.SetActive(false);
				this.sky.gameObject.transform.Find("Clouds").gameObject.SetActive(false);
				this.sky.gameObject.transform.Find("Moon").gameObject.SetActive(false);
				this.sky.gameObject.transform.Find("Space").gameObject.SetActive(false);
				this.sky.gameObject.transform.Find("Stars").gameObject.SetActive(false);
				this.sky.gameObject.transform.Find("Atmosphere").gameObject.SetActive(false);
				RenderSettings.fog = true;
				RenderSettings.fogMode = FogMode.Exponential;
				RenderSettings.fogDensity = this.fog_density;
				RenderSettings.fogColor = this.waterColor;
				base.gameObject.GetComponent<Camera>().backgroundColor = this.waterColor;
			}
			else
			{
				RenderSettings.fog = false;
				RenderSettings.fogDensity = 0f;
				this.sky.gameObject.transform.Find("Billboards").gameObject.SetActive(true);
				this.sky.gameObject.transform.Find("Clouds").gameObject.SetActive(true);
				this.sky.gameObject.transform.Find("Moon").gameObject.SetActive(true);
				this.sky.gameObject.transform.Find("Space").gameObject.SetActive(true);
				this.sky.gameObject.transform.Find("Stars").gameObject.SetActive(true);
				this.sky.gameObject.transform.Find("Atmosphere").gameObject.SetActive(true);
				this.sky.cameraIsUnderwater = false;
				base.gameObject.GetComponent<Camera>().backgroundColor = this.CamBackColor;
			}
			this.CamInWater = InWater;
		}
	}

	private bool CamInWater;

	private Drivetrain dt;

	private int cc;

	private Transform pos;

	private bool was_in_water;

	public GameObject[] was;

	private WaterDescription[] wd;

	public Color waterColor;

	public float fog_density;

	private TOD_Sky sky;

	private Color CamBackColor;
}
