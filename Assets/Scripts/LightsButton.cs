using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class LightsButton : MonoBehaviour
{
	private void OnClick()
	{
		AxisCarController axisCarController = (AxisCarController)this.pcar.gameObject.GetComponent(typeof(AxisCarController));
		axisCarController.NeedSwitchLight = true;
		if (this.useHands)
		{
			this.ha.lhandDownTime = Time.timeSinceLevelLoad;
		}
	}

	private void Start()
	{
		Highway highway = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		this.pcar = highway.car.transform;
		this.useHands = (ObscuredPrefs.GetInt("hands", 1) > 0);
		if (this.useHands)
		{
			AxisCarController axisCarController = (AxisCarController)highway.car.GetComponent(typeof(AxisCarController));
			this.ha = (hands)axisCarController.Hands.gameObject.GetComponent(typeof(hands));
		}
	}

	private Transform pcar;

	private AxisCarController ac;

	private Highway hw;

	private hands ha;

	private bool useHands;
}
