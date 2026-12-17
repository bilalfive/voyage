using System;
using UnityEngine;

public class CamSwitchButton : MonoBehaviour
{
	private void OnClick()
	{
		if (!this.pcar)
		{
			this.SetPcar();
		}
		else
		{
			this.ac.NeedSwitchView = true;
		}
	}

	public void SetPcar()
	{
		Highway highway = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		this.pcar = highway.car.transform;
		this.ac = (AxisCarController)this.pcar.gameObject.GetComponent(typeof(AxisCarController));
	}

	public int GearDelta;

	private Transform pcar;

	private AxisCarController ac;
}
