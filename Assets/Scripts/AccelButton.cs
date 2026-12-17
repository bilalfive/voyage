using System;
using UnityEngine;

public class AccelButton : MonoBehaviour
{
	private void Awake()
	{
		this.btn = (UIButton)base.gameObject.GetComponent(typeof(UIButton));
	}

	private void OnPress(bool IsPressed)
	{
		if (this.loaded)
		{
			this.ac.throttle_pedal = IsPressed;
		}
	}

	[HideInInspector]
	public bool loaded;

	[HideInInspector]
	public AxisCarController ac;

	[HideInInspector]
	private UIButton btn;
}
