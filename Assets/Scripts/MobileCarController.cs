using System;
using UnityEngine;

public class MobileCarController : CarController
{
	protected override void GetInput(out float throttleInput, out float brakeInput, out float steerInput, out float handbrakeInput, out float clutchInput, out bool startEngineInput, out int targetGear)
	{
		clutchInput = 0f;
		startEngineInput = false;
		steerInput = Mathf.Clamp(-Input.acceleration.y, -1f, 1f);
		throttleInput = 0f;
		brakeInput = 0f;
		handbrakeInput = 0f;
		bool flag = false;
		bool flag2 = false;
		int touchCount = UnityEngine.Input.touchCount;
		for (int i = 0; i < touchCount; i++)
		{
			Touch touch = UnityEngine.Input.GetTouch(i);
			if (touch.phase != TouchPhase.Ended && this.throttleButton != null && this.throttleButton.texture != null && this.throttleButton.texture.HitTest(touch.position))
			{
				throttleInput = 1f;
				Color color = this.throttleButton.texture.color;
				color.a = this.throttleButton.alphaButtonDown;
				this.throttleButton.texture.color = color;
			}
			if (touch.phase != TouchPhase.Ended && this.brakeButton != null && this.brakeButton.texture != null && this.brakeButton.texture.HitTest(touch.position))
			{
				brakeInput = 1f;
				Color color2 = this.brakeButton.texture.color;
				color2.a = this.brakeButton.alphaButtonDown;
				this.brakeButton.texture.color = color2;
			}
			if (touch.phase != TouchPhase.Ended && this.handbrakeButton != null && this.handbrakeButton.texture != null && this.handbrakeButton.texture.HitTest(touch.position))
			{
				handbrakeInput = 1f;
				Color color3 = this.handbrakeButton.texture.color;
				color3.a = this.handbrakeButton.alphaButtonDown;
				this.handbrakeButton.texture.color = color3;
			}
			if (touch.phase == TouchPhase.Began && this.gearUpButton != null && this.gearUpButton.texture != null && this.gearUpButton.texture.HitTest(touch.position))
			{
				flag = true;
				Color color4 = this.gearUpButton.texture.color;
				color4.a = this.gearUpButton.alphaButtonDown;
				this.gearUpButton.texture.color = color4;
			}
			if (touch.phase == TouchPhase.Began && this.gearDownButton != null && this.gearDownButton.texture != null && this.gearDownButton.texture.HitTest(touch.position))
			{
				flag2 = true;
				Color color5 = this.gearDownButton.texture.color;
				color5.a = this.gearDownButton.alphaButtonDown;
				this.gearDownButton.texture.color = color5;
			}
		}
		targetGear = this.drivetrain.gear;
		if (flag && !flag2)
		{
			targetGear++;
		}
		else if (flag2 && !flag)
		{
			targetGear--;
		}
		if (this.throttleButton != null && this.throttleButton.texture != null && throttleInput < 1.401298E-45f)
		{
			Color color6 = this.throttleButton.texture.color;
			color6.a = this.throttleButton.alphaButtonReleased;
			this.throttleButton.texture.color = color6;
		}
		if (this.brakeButton != null && this.brakeButton.texture != null && brakeInput < 1.401298E-45f)
		{
			Color color7 = this.brakeButton.texture.color;
			color7.a = this.brakeButton.alphaButtonReleased;
			this.brakeButton.texture.color = color7;
		}
		if (this.handbrakeButton != null && this.handbrakeButton.texture != null && handbrakeInput < 1.401298E-45f)
		{
			Color color8 = this.handbrakeButton.texture.color;
			color8.a = this.handbrakeButton.alphaButtonReleased;
			this.handbrakeButton.texture.color = color8;
		}
		if (this.gearUpButton != null && this.gearUpButton.texture != null && !flag)
		{
			Color color9 = this.gearUpButton.texture.color;
			color9.a = this.gearUpButton.alphaButtonReleased;
			this.gearUpButton.texture.color = color9;
		}
		if (this.gearDownButton != null && this.gearDownButton.texture != null && !flag2)
		{
			Color color10 = this.gearDownButton.texture.color;
			color10.a = this.gearDownButton.alphaButtonReleased;
			this.gearDownButton.texture.color = color10;
		}
	}

	public MobileCarController.TouchButton throttleButton;

	public MobileCarController.TouchButton brakeButton;

	public MobileCarController.TouchButton handbrakeButton;

	public MobileCarController.TouchButton gearUpButton;

	public MobileCarController.TouchButton gearDownButton;

	[Serializable]
	public class TouchButton
	{
		public GUITexture texture;

		public float alphaButtonDown = 0.2f;

		public float alphaButtonReleased = 0.3f;
	}
}
