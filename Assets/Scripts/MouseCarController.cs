using System;
using UnityEngine;

public class MouseCarController : CarController
{
	protected override void GetInput(out float throttleInput, out float brakeInput, out float steerInput, out float handbrakeInput, out float clutchInput, out bool startEngineInput, out int targetGear)
	{
		startEngineInput = Input.GetButtonDown(this.startEngineButton);
		if (Input.GetMouseButton(0))
		{
			throttleInput = 1f;
		}
		else
		{
			throttleInput = 0f;
		}
		if (Input.GetMouseButton(1))
		{
			brakeInput = 1f;
		}
		else
		{
			brakeInput = 0f;
		}
		if (Input.GetMouseButton(2))
		{
			handbrakeInput = 1f;
		}
		else
		{
			handbrakeInput = 0f;
		}
		steerInput = (UnityEngine.Input.mousePosition.x - (float)Screen.width * 0.5f) / (float)Screen.width * 2f;
		clutchInput = UnityEngine.Input.GetAxisRaw(this.clutchAxis);
		targetGear = this.drivetrain.gear;
		if (Input.GetButtonDown(this.shiftUpButton))
		{
			targetGear++;
		}
		if (Input.GetButtonDown(this.shiftDownButton))
		{
			targetGear--;
		}
	}

	public string clutchAxis = "Clutch";

	public string shiftUpButton = "ShiftUp";

	public string shiftDownButton = "ShiftDown";

	public string startEngineButton = "StartEngine";
}
