using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Camera-Control/SmoothCameraAdvanced")]
internal class SmoothCameraAdvanced : MonoBehaviour
{
	public static SmoothCameraAdvanced Instance
	{
		get
		{
			if (SmoothCameraAdvanced.instance == null)
			{
				SmoothCameraAdvanced.instance = (UnityEngine.Object.FindObjectOfType(typeof(SmoothCameraAdvanced)) as SmoothCameraAdvanced);
			}
			if (SmoothCameraAdvanced.instance == null && Camera.main != null)
			{
				SmoothCameraAdvanced.instance = (Camera.main.gameObject.AddComponent(typeof(SmoothCameraAdvanced)) as SmoothCameraAdvanced);
			}
			return SmoothCameraAdvanced.instance;
		}
	}

	private static Transform CameraTransform
	{
		get
		{
			if (SmoothCameraAdvanced.Instance.ourCameraTransform == null)
			{
				SmoothCameraAdvanced.Instance.ourCameraTransform = SmoothCameraAdvanced.Instance.transform;
				SmoothCameraAdvanced.Bumper.Ignores.Add(SmoothCameraAdvanced.Instance.ourCameraTransform);
			}
			return SmoothCameraAdvanced.Instance.ourCameraTransform;
		}
	}

	public static Transform Target
	{
		get
		{
			return SmoothCameraAdvanced.Instance.target;
		}
		set
		{
			SmoothCameraAdvanced.Bumper.Ignores.Remove(SmoothCameraAdvanced.Instance.target);
			SmoothCameraAdvanced.Instance.target = value;
			SmoothCameraAdvanced.Bumper.Ignores.Add(SmoothCameraAdvanced.Instance.target);
		}
	}

	public static CameraBumper Bumper
	{
		get
		{
			return SmoothCameraAdvanced.Instance.bumper;
		}
		set
		{
			SmoothCameraAdvanced.Instance.bumper = value;
		}
	}

	public static List<CameraControl> Controls
	{
		get
		{
			return SmoothCameraAdvanced.Instance.controls;
		}
		set
		{
			SmoothCameraAdvanced.Instance.controls = value;
		}
	}

	public static Vector3 LookAtOffset
	{
		get
		{
			return SmoothCameraAdvanced.Instance.lookAtOffset;
		}
		set
		{
			SmoothCameraAdvanced.Instance.lookAtOffset = value;
		}
	}

	private static Vector3 RuntimeOffset
	{
		get
		{
			return new Vector3(SmoothCameraAdvanced.PanX.Current, SmoothCameraAdvanced.PanY.Current, 0f);
		}
		set
		{
			SmoothCameraAdvanced.PanX.Current = value.x;
		}
	}

	private static SmoothCameraAdvanced.MovementType RotationType
	{
		get
		{
			return SmoothCameraAdvanced.Instance.rotationType;
		}
		set
		{
			SmoothCameraAdvanced.Instance.rotationType = value;
		}
	}

	public static SmoothCameraAdvanced.MovementType TranslationType
	{
		get
		{
			return SmoothCameraAdvanced.Instance.translationType;
		}
		set
		{
			SmoothCameraAdvanced.Instance.translationType = value;
		}
	}

	public static LimitedFloat Distance
	{
		get
		{
			return SmoothCameraAdvanced.Instance.distance;
		}
		set
		{
			SmoothCameraAdvanced.Instance.distance = value;
		}
	}

	public static LimitedFloat Height
	{
		get
		{
			return SmoothCameraAdvanced.Instance.height;
		}
		set
		{
			SmoothCameraAdvanced.Instance.height = value;
		}
	}

	public static LimitedFloat PanX
	{
		get
		{
			return SmoothCameraAdvanced.Instance.panX;
		}
		set
		{
			SmoothCameraAdvanced.Instance.panX = value;
		}
	}

	public static LimitedFloat PanY
	{
		get
		{
			return SmoothCameraAdvanced.Instance.panY;
		}
		set
		{
			SmoothCameraAdvanced.Instance.panY = value;
		}
	}

	public static float Damping
	{
		get
		{
			return SmoothCameraAdvanced.Instance.damping;
		}
		set
		{
			SmoothCameraAdvanced.Instance.damping = value;
		}
	}

	public static float RotationDamping
	{
		get
		{
			return SmoothCameraAdvanced.Instance.rotationDamping;
		}
		set
		{
			SmoothCameraAdvanced.Instance.rotationDamping = value;
		}
	}

	private void Reset()
	{
		SmoothCameraAdvanced.Controls.Add(new CameraControl(TargetEnum.Distance, MouseCodeEnum.ScrollWheel, 2f));
		SmoothCameraAdvanced.Controls.Add(new CameraControl(TargetEnum.Height, MouseCodeEnum.ScrollWheel, 1f));
		SmoothCameraAdvanced.Controls.Add(new CameraControl(TargetEnum.PanY, MouseCodeEnum.ScrollWheel, 0.5f));
		SmoothCameraAdvanced.Controls.Add(new CameraControl(TargetEnum.PanX, KeyCode.LeftArrow, -1f));
		SmoothCameraAdvanced.Controls.Add(new CameraControl(TargetEnum.PanX, KeyCode.RightArrow, 1f));
	}

	private void Awake()
	{
		if (this.target)
		{
			SmoothCameraAdvanced.FocusOn(this.target);
		}
	}

	public void Update()
	{
		this.UpdateControls();
		this.UpdateCameraPosition();
	}

	private void UpdateControls()
	{
		foreach (CameraControl cameraControl in this.controls)
		{
			if (cameraControl.Value != 0f)
			{
				switch (cameraControl.Target)
				{
				case TargetEnum.Height:
					SmoothCameraAdvanced.Height += cameraControl.Value;
					break;
				case TargetEnum.Distance:
					SmoothCameraAdvanced.Distance += cameraControl.Value;
					break;
				case TargetEnum.PanX:
					SmoothCameraAdvanced.PanX += cameraControl.Value;
					break;
				case TargetEnum.PanY:
					SmoothCameraAdvanced.PanY += cameraControl.Value;
					break;
				}
			}
		}
	}

	private void UpdateCameraPosition()
	{
		Vector3 vector = this.target.TransformPoint(SmoothCameraAdvanced.PanX.Current, this.height.Current, -this.distance.Current);
		if (vector != SmoothCameraAdvanced.CameraTransform.position)
		{
			vector = SmoothCameraAdvanced.Bumper.UpdatePosition(this.target, SmoothCameraAdvanced.CameraTransform, vector, Time.deltaTime * this.damping);
			switch (this.translationType)
			{
			case SmoothCameraAdvanced.MovementType.Instant:
				SmoothCameraAdvanced.CameraTransform.position = vector;
				break;
			case SmoothCameraAdvanced.MovementType.LinearInterpolation:
				SmoothCameraAdvanced.CameraTransform.position = Vector3.Lerp(SmoothCameraAdvanced.CameraTransform.position, vector, Time.deltaTime * this.damping);
				break;
			case SmoothCameraAdvanced.MovementType.SphericalLinearInterpolation:
				SmoothCameraAdvanced.CameraTransform.position = Vector3.Slerp(SmoothCameraAdvanced.CameraTransform.position, vector, Time.deltaTime * this.damping);
				break;
			}
			Vector3 a = this.target.TransformPoint(this.lookAtOffset + SmoothCameraAdvanced.RuntimeOffset);
			Quaternion to = Quaternion.LookRotation(a - SmoothCameraAdvanced.CameraTransform.position, this.target.up);
			switch (this.rotationType)
			{
			case SmoothCameraAdvanced.MovementType.Instant:
				SmoothCameraAdvanced.CameraTransform.rotation = Quaternion.LookRotation(a - SmoothCameraAdvanced.CameraTransform.position, this.target.up);
				break;
			case SmoothCameraAdvanced.MovementType.LinearInterpolation:
				SmoothCameraAdvanced.CameraTransform.rotation = Quaternion.Lerp(SmoothCameraAdvanced.CameraTransform.rotation, to, Time.deltaTime * this.rotationDamping);
				break;
			case SmoothCameraAdvanced.MovementType.SphericalLinearInterpolation:
				SmoothCameraAdvanced.CameraTransform.rotation = Quaternion.Slerp(SmoothCameraAdvanced.CameraTransform.rotation, to, Time.deltaTime * this.rotationDamping);
				break;
			}
		}
	}

	public static void FocusOn(Transform argTarget)
	{
		SmoothCameraAdvanced.Target = argTarget;
		SmoothCameraAdvanced.CameraTransform.parent = SmoothCameraAdvanced.Target;
		PropsUnityObject propsUnityObject = SmoothCameraAdvanced.Target.GetComponent(typeof(PropsUnityObject)) as PropsUnityObject;
		if (propsUnityObject)
		{
			float y = propsUnityObject.Renderer.bounds.size.y;
			SmoothCameraAdvanced.LookAtOffset = Vector3.up * y;
			SmoothCameraAdvanced.Height.Current = y + 0.5f;
			SmoothCameraAdvanced.Distance.Current = y + 1f;
			SmoothCameraAdvanced.PanY.Current = 0f;
			SmoothCameraAdvanced.PanX.Current = 0f;
		}
	}

	public static void ResetPosition()
	{
		PropsUnityObject propsUnityObject = SmoothCameraAdvanced.Target.GetComponent(typeof(PropsUnityObject)) as PropsUnityObject;
		float y = propsUnityObject.Renderer.bounds.size.y;
		SmoothCameraAdvanced.LookAtOffset = Vector3.up * y;
		SmoothCameraAdvanced.PanX.Current = 0f;
	}

	private static SmoothCameraAdvanced instance;

	private Transform ourCameraTransform;

	[SerializeField]
	private Transform target;

	[SerializeField]
	public CameraBumper bumper;

	[SerializeField]
	private List<CameraControl> controls = new List<CameraControl>();

	[SerializeField]
	private Vector3 lookAtOffset;

	private Vector3 runtimeOffset = Vector3.zero;

	[SerializeField]
	private SmoothCameraAdvanced.MovementType rotationType = SmoothCameraAdvanced.MovementType.SphericalLinearInterpolation;

	[SerializeField]
	private SmoothCameraAdvanced.MovementType translationType = SmoothCameraAdvanced.MovementType.SphericalLinearInterpolation;

	[SerializeField]
	private LimitedFloat distance = new LimitedFloat(3f, 1f, 10f);

	[SerializeField]
	private LimitedFloat height = new LimitedFloat(1f, 1f, 5f);

	[SerializeField]
	private LimitedFloat panX = new LimitedFloat(0f, -1f, 1f);

	[SerializeField]
	private LimitedFloat panY = new LimitedFloat(0f, 0f, 2f);

	[SerializeField]
	private float damping = 5f;

	[SerializeField]
	private float rotationDamping = 10f;

	public enum MovementType
	{
		Instant,
		LinearInterpolation,
		SphericalLinearInterpolation
	}
}
