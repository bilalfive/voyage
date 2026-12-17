using System;
using UnityEngine;

public class BrakeButton : MonoBehaviour
{
	private void Awake()
	{
		this.btn = (UIButton)base.gameObject.GetComponent(typeof(UIButton));
	}

	private void FixedUpdate()
	{
		if (this.loaded)
		{
			this.ac.brake_pedal = (this.btn.state == UIButtonColor.State.Pressed);
		}
	}

	[HideInInspector]
	public bool loaded;

	[HideInInspector]
	public AxisCarController ac;

	[HideInInspector]
	private UIButton btn;
}
