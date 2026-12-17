using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class IgnitionButton : MonoBehaviour
{
	private void Awake()
	{
		this.btn = (UIButton)base.gameObject.GetComponent(typeof(UIButton));
	}

	private void OnPress(bool IsPressed)
	{
		if (this.loaded)
		{
			this.ac.start_engine = IsPressed;
			if (this.useHands && IsPressed)
			{
				if (Time.timeSinceLevelLoad - this.ha.rhandDownStarterTime < 0.2f)
				{
					this.ha.rhandDownStarterTime = Time.timeSinceLevelLoad - 0.2f;
				}
				else
				{
					this.ha.rhandDownStarterTime = Time.timeSinceLevelLoad;
				}
				UnityEngine.Debug.Log("ignition");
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

	[HideInInspector]
	public bool loaded;

	[HideInInspector]
	public AxisCarController ac;

	[HideInInspector]
	private UIButton btn;

	private hands ha;

	private bool useHands;

	private Transform pcar;
}
