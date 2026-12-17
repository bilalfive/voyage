using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class GearButton : MonoBehaviour
{
	private void OnClick()
	{
		if (!this.pcar)
		{
			this.SetPcar();
		}
		else
		{
			this.ac.gearDelta = this.GearDelta;
			if (this.useHands)
			{
				this.ha.rhandDownTime = Time.timeSinceLevelLoad;
			}
		}
	}

	public void SetPcar()
	{
		Highway highway = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		this.pcar = highway.car.transform;
		this.ac = (AxisCarController)this.pcar.gameObject.GetComponent(typeof(AxisCarController));
		this.useHands = (ObscuredPrefs.GetInt("hands", 1) > 0);
		if (this.useHands)
		{
			AxisCarController axisCarController = (AxisCarController)highway.car.GetComponent(typeof(AxisCarController));
			this.ha = (hands)axisCarController.Hands.gameObject.GetComponent(typeof(hands));
		}
	}

	public int GearDelta;

	private Transform pcar;

	private AxisCarController ac;

	private hands ha;

	private bool useHands;
}
