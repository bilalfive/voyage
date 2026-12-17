using System;
using UnityEngine;

[Serializable]
public class CameraControl
{
	public CameraControl()
	{
		this.stepSize = 1f;
	}

	public CameraControl(TargetEnum argTarget, KeyCode argKeyCode, float argStepSize)
	{
		this.target = argTarget;
		this.keyCode = argKeyCode;
		this.stepSize = argStepSize;
	}

	public CameraControl(TargetEnum argTarget, MouseCodeEnum argMouseCode, float argStepSize)
	{
		this.target = argTarget;
		this.mouseCode = argMouseCode;
		this.stepSize = argStepSize;
	}

	public CameraControl(TargetEnum argTarget, KeyCode argKeyCode, MouseCodeEnum argMouseCode, float argStepSize)
	{
		this.target = argTarget;
		this.keyCode = argKeyCode;
		this.mouseCode = argMouseCode;
		this.stepSize = argStepSize;
	}

	public TargetEnum Target
	{
		get
		{
			return this.target;
		}
		set
		{
			this.target = value;
		}
	}

	public float StepSize
	{
		get
		{
			return this.stepSize;
		}
		set
		{
			this.stepSize = value;
		}
	}

	public MouseCodeEnum MouseCode
	{
		get
		{
			return this.mouseCode;
		}
		set
		{
			this.mouseCode = value;
		}
	}

	public KeyCode KeyCode
	{
		get
		{
			return this.keyCode;
		}
		set
		{
			this.keyCode = value;
		}
	}

	public bool IsPressed
	{
		get
		{
			return UnityEngine.Input.GetKey(this.keyCode);
		}
	}

	public float Value
	{
		get
		{
			float num = 0f;
			switch (this.mouseCode)
			{
			case MouseCodeEnum.ScrollWheel:
				num = -Input.GetAxis("Mouse ScrollWheel") * this.StepSize * 100f * Time.deltaTime;
				break;
			case MouseCodeEnum.X:
				num = UnityEngine.Input.GetAxis("Mouse X") * this.StepSize * 100f * Time.deltaTime;
				break;
			case MouseCodeEnum.Y:
				num = UnityEngine.Input.GetAxis("Mouse Y") * this.StepSize * 100f * Time.deltaTime;
				break;
			}
			if (num == 0f && this.IsPressed)
			{
				num = this.StepSize * Time.deltaTime;
			}
			return num;
		}
	}

	[SerializeField]
	private TargetEnum target = TargetEnum.Distance;

	[SerializeField]
	private float stepSize = 1f;

	[SerializeField]
	private MouseCodeEnum mouseCode;

	[SerializeField]
	private KeyCode keyCode;
}
