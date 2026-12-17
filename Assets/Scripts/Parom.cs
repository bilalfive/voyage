using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class Parom : MonoBehaviour
{
	private void Awake()
	{
		this.LoadPlayerCar();
	}

	private void Update()
	{
		base.transform.position = base.transform.position + 2f * base.transform.forward * Time.deltaTime;
	}

	private void LoadPlayerCar()
	{
		this.CarName = ObscuredPrefs.GetString("CarName", "Uaz");
		if (this.car)
		{
			UnityEngine.Object.DestroyImmediate(this.car);
		}
		this.car = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(this.CarName, typeof(GameObject)));
		this.car.transform.position = GameObject.Find("StartPos").transform.position;
		this.car.transform.rotation = GameObject.Find("StartPos").transform.rotation;
		AxisCarController axisCarController = (AxisCarController)this.car.GetComponent(typeof(AxisCarController));
		axisCarController.Init();
		axisCarController.NeedSwitchView = true;
	}

	private string CarName;

	private GameObject car;

	private float AccelForce;

	private Transform cam;
}
