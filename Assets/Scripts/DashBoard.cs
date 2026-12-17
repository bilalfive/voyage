using System;
using UnityEngine;

[ExecuteInEditMode]
public class DashBoard : MonoBehaviour
{
	private void Start()
	{
		this.drivetrain = base.transform.parent.GetComponent<Drivetrain>();
		this.ax = base.transform.parent.GetComponent<AxisCarController>();
		if (this.digitalSpeedoOnBoard != null)
		{
			this.textMeshSpeed = this.digitalSpeedoOnBoard.GetComponent<TextMesh>();
		}
		if (this.digitalGearOnBoard != null)
		{
			this.textMeshGear = this.digitalGearOnBoard.GetComponent<TextMesh>();
		}
		if (this.digitalSpeedoUnit == DashBoard.Unit.Kmh)
		{
			this.factor = 3.6f;
		}
		else
		{
			this.factor = 2.237f;
		}
	}

	private void OnGUI()
	{
		if (this.speedoMeterType == DashBoard.SpeedoMeterType.RigidBody)
		{
			this.absVelo = Mathf.Abs(this.drivetrain.velo);
		}
		else
		{
			this.absVelo = Mathf.Abs(this.drivetrain.wheelTireVelo);
		}
		this.speedoMeterVelo = this.absVelo * 3.6f;
		this.digitalSpeedoVelo = this.absVelo * this.factor;
		GUI.depth = this.depth;
		if (this.RPMFactor < 0f)
		{
			this.RPMFactor = 0f;
		}
		if (this.drivetrain)
		{
			this.actualtachoMeterNeedleAngle = this.drivetrain.rpm * (this.RPMFactor / 10f) + this.tachoMeterNeedleAngle;
		}
		if (this.RPMFactor2 < 0f)
		{
			this.RPMFactor2 = 0f;
		}
		if (this.drivetrain)
		{
			this.actualtachoMeterNeedleAngle2 = this.drivetrain.rpm * (this.RPMFactor2 / 10f) + this.tachoMeterNeedleAngle2;
		}
		if (this.speedoMeterFactor < 0.5f)
		{
			this.speedoMeterFactor = 0.5f;
		}
		if (this.drivetrain)
		{
			if (this.use_double_section_speedometer)
			{
				if (this.speedoMeterVelo >= (float)this.second_section_speed_start)
				{
					this.actualspeedoMeterNeedleAngle = (this.speedoMeterVelo - (float)this.second_section_speed_start) * this.speedoMeterFactor + this.speedoMeterNeedleAngle + this.speedoMeterFactor_first_section * (float)this.second_section_speed_start;
				}
				else
				{
					this.actualspeedoMeterNeedleAngle = this.speedoMeterVelo * this.speedoMeterFactor_first_section + this.speedoMeterNeedleAngle;
				}
			}
			else
			{
				this.actualspeedoMeterNeedleAngle = this.speedoMeterVelo * this.speedoMeterFactor + this.speedoMeterNeedleAngle;
			}
		}
		if (!Application.isPlaying || this.showGUIDashboard)
		{
			if (this.tachoMeter)
			{
				float num = 0f;
				if (this.tachoMeterDocking == DashBoard.Docking.Right)
				{
					num = (float)(Screen.width - this.speedoMeter.width);
				}
				this.tachoMeterRect = new Rect(this.tachoMeterPosition.x + num, (float)(Screen.height - this.tachoMeter.height) - this.tachoMeterPosition.y + 4f, (float)this.tachoMeter.width * this.tachoMeterDimension, (float)this.tachoMeter.height * this.tachoMeterDimension);
				if (this.tachoMeterNeedle)
				{
					if (this.tachoMeterNeedleSize == Vector2.zero)
					{
						this.tachoMeterNeedleSize.x = (float)this.tachoMeterNeedle.width;
						this.tachoMeterNeedleSize.y = (float)this.tachoMeterNeedle.height;
					}
					this.tachoMeterNeedleRect = new Rect(this.tachoMeterRect.x + this.tachoMeterRect.width / 2f - this.tachoMeterNeedleSize.x * this.tachoMeterDimension * 0.5f, this.tachoMeterRect.y + this.tachoMeterRect.height / 2f - this.tachoMeterNeedleSize.y * this.tachoMeterDimension * 0.5f, this.tachoMeterNeedleSize.x * this.tachoMeterDimension, this.tachoMeterNeedleSize.y * this.tachoMeterDimension);
					this.pivot = new Vector2(this.tachoMeterNeedleRect.xMin + this.tachoMeterNeedleRect.width * 0.5f, this.tachoMeterNeedleRect.yMin + this.tachoMeterNeedleRect.height * 0.5f);
				}
			}
			if (this.speedoMeter)
			{
				float num2 = 0f;
				if (this.speedoMeterDocking == DashBoard.Docking.Right)
				{
					num2 = (float)(Screen.width - this.speedoMeter.width);
				}
				Rect rect = new Rect(this.speedoMeterPosition.x + num2, (float)(Screen.height - this.speedoMeter.height) - this.speedoMeterPosition.y + 4f, (float)this.speedoMeter.width * this.speedoMeterDimension, (float)this.speedoMeter.height * this.speedoMeterDimension);
				if (this.speedoMeterNeedle)
				{
					if (this.speedoMeterNeedleSize == Vector2.zero)
					{
						this.speedoMeterNeedleSize.x = (float)this.speedoMeterNeedle.width;
						this.speedoMeterNeedleSize.y = (float)this.speedoMeterNeedle.height;
					}
					this.speedoMeterNeedleRect = new Rect(rect.x + rect.width / 2f - this.speedoMeterNeedleSize.x * this.speedoMeterDimension * 0.5f, rect.y + rect.height / 2f - this.speedoMeterNeedleSize.y * this.speedoMeterDimension * 0.5f, this.speedoMeterNeedleSize.x * this.speedoMeterDimension, this.speedoMeterNeedleSize.y * this.speedoMeterDimension);
					this.pivot = new Vector2(this.speedoMeterNeedleRect.xMin + this.speedoMeterNeedleRect.width * 0.5f, this.speedoMeterNeedleRect.yMin + this.speedoMeterNeedleRect.height * 0.5f);
					Matrix4x4 matrix = GUI.matrix;
					GUIUtility.RotateAroundPivot(this.actualspeedoMeterNeedleAngle, this.pivot);
					GUI.matrix = matrix;
				}
			}
			this.sign = 1;
			this.shift = 0;
			if (this.dashboardLightsDocking == DashBoard.Docking.Right)
			{
				this.sign = -1;
				this.shift = Mathf.RoundToInt((float)Screen.width - (float)(this.TCS.width * 3) * this.dashboardLightsDimension);
			}
			bool flag = this.carController == null;
			if (this.TCS)
			{
				if (!flag)
				{
					bool tcstriggered = this.carController.TCSTriggered;
				}
				else if (!Application.isPlaying)
				{
				}
			}
			if (this.ABS)
			{
				if (!flag)
				{
					bool abstriggered = this.carController.ABSTriggered;
				}
				else if (!Application.isPlaying)
				{
				}
			}
			if (this.ESP)
			{
				if (!flag)
				{
					bool esptriggered = this.carController.ESPTriggered;
				}
				else if (!Application.isPlaying)
				{
				}
			}
			if (this.throttleMonitor)
			{
				float num3 = 0f;
				if (!flag)
				{
					num3 = this.carController.throttle;
				}
				else if (!Application.isPlaying)
				{
					num3 = 1f;
				}
				Rect rect2 = new Rect(this.pedalsMonitorPosition.x + (float)Screen.width - 10f, (float)Screen.height - this.pedalsMonitorPosition.y, 10f, (float)(-(float)this.throttleMonitor.height) * num3);
			}
			if (this.brakeMonitor)
			{
				float num4 = 0f;
				if (!flag)
				{
					num4 = this.carController.brake;
				}
				else if (!Application.isPlaying)
				{
					num4 = 1f;
				}
				Rect rect3 = new Rect(this.pedalsMonitorPosition.x - 12f + (float)Screen.width - 10f, (float)Screen.height - this.pedalsMonitorPosition.y, 10f, (float)(-(float)this.brakeMonitor.height) * num4);
			}
			if (this.clutchMonitor)
			{
				float num5 = 0f;
				if (this.drivetrain != null && this.drivetrain.clutch != null)
				{
					num5 = this.drivetrain.clutch.GetClutchPosition();
				}
				else if (!Application.isPlaying)
				{
					num5 = 0f;
				}
				Rect rect4 = new Rect(this.pedalsMonitorPosition.x - 24f + (float)Screen.width - 10f, (float)Screen.height - this.pedalsMonitorPosition.y, 10f, (float)(-(float)this.clutchMonitor.height) * (1f - num5));
			}
			if (this.drivetrain)
			{
				this.sign = 1;
				this.shift = 0;
				if (this.gearMonitorDocking == DashBoard.Docking.Right)
				{
					this.sign = -1;
					this.shift = Screen.width - 25;
				}
				this.gearRect = new Rect((float)this.sign * this.gearMonitorPosition.x + (float)this.shift, -this.gearMonitorPosition.y + (float)Screen.height - 50f, 50f, 50f);
				this.sign = 1;
				this.shift = 0;
				if (this.digitalSpeedoDocking == DashBoard.Docking.Right)
				{
					this.sign = -1;
					this.shift = Screen.width - 25;
				}
				this.speedoRect = new Rect((float)this.sign * this.digitalSpeedoPosition.x + (float)this.shift, -this.digitalSpeedoPosition.y + (float)Screen.height - 50f, 50f, 50f);
			}
		}
		if (this.textMeshSpeed != null)
		{
			this.textMeshSpeed.text = string.Empty + Mathf.Round(this.digitalSpeedoVelo);
		}
		if (this.tachoMeterNeedleOnBoard != null)
		{
			if (float.IsNaN(this.actualtachoMeterNeedleAngle))
			{
				this.actualtachoMeterNeedleAngle = 0f;
			}
			this.tachoMeterNeedleOnBoard.transform.localRotation = Quaternion.Euler(this.tachoMeterNeedleOnBoard.transform.localEulerAngles.x, this.tachoMeterNeedleOnBoard.transform.localEulerAngles.y, this.actualtachoMeterNeedleAngle);
		}
		if (this.tachoMeterNeedleOnBoard2 != null)
		{
			this.tachoMeterNeedleOnBoard2.localRotation = Quaternion.Euler(this.tachoMeterNeedleOnBoard2.localEulerAngles.x, this.tachoMeterNeedleOnBoard2.transform.localEulerAngles.y, this.actualtachoMeterNeedleAngle2);
		}
		if (this.speedoMeterNeedleOnBoard != null)
		{
			this.speedoMeterNeedleOnBoard.transform.localRotation = Quaternion.Euler(this.speedoMeterNeedleOnBoard.transform.localEulerAngles.x, this.speedoMeterNeedleOnBoard.transform.localEulerAngles.y, this.actualspeedoMeterNeedleAngle);
		}
		if (this.textMeshGear != null)
		{
			if (this.drivetrain.gear < this.drivetrain.neutral)
			{
				this.textMeshGear.text = "R";
			}
			else if (this.drivetrain.gear == this.drivetrain.neutral)
			{
				this.textMeshGear.text = "H";
			}
			else
			{
				this.textMeshGear.text = string.Empty + (this.drivetrain.gear - this.drivetrain.neutral);
			}
		}
		if (this.boost_gauge_arrow)
		{
			this.boost_gauge_arrow_actual = this.drivetrain.boost * this.boost_gauge_factor + this.boost_gauge_arrow_start;
			this.boost_gauge_arrow.localRotation = Quaternion.Euler(this.boost_gauge_arrow.localEulerAngles.x, this.boost_gauge_arrow.localEulerAngles.y, this.boost_gauge_arrow_actual);
		}
	}

	public int depth = 2;

	public Texture2D tachoMeter;

	[HideInInspector]
	public bool tachoMeterDisabled;

	public Vector2 tachoMeterPosition;

	public DashBoard.Docking tachoMeterDocking;

	public float tachoMeterDimension = 1f;

	public Texture2D tachoMeterNeedle;

	public Vector2 tachoMeterNeedleSize;

	public float tachoMeterNeedleAngle;

	private float actualtachoMeterNeedleAngle;

	public float RPMFactor = 3.5714f;

	public Texture2D speedoMeter;

	[HideInInspector]
	public bool speedoMeterDisabled;

	public Vector2 speedoMeterPosition;

	public DashBoard.Docking speedoMeterDocking = DashBoard.Docking.Right;

	public float speedoMeterDimension = 1f;

	public Texture2D speedoMeterNeedle;

	public Vector2 speedoMeterNeedleSize;

	public float speedoMeterNeedleAngle;

	private float actualspeedoMeterNeedleAngle;

	public float speedoMeterFactor;

	public DashBoard.SpeedoMeterType speedoMeterType;

	public DashBoard.Unit digitalSpeedoUnit;

	public GUIStyle digitalSpeedoStyle;

	public Vector2 digitalSpeedoPosition;

	public DashBoard.Docking digitalSpeedoDocking;

	public GUIStyle gearMonitorStyle;

	public Vector2 gearMonitorPosition;

	public DashBoard.Docking gearMonitorDocking;

	public Texture2D clutchMonitor;

	public Texture2D throttleMonitor;

	public Texture2D brakeMonitor;

	public Vector2 pedalsMonitorPosition;

	public Texture2D ABS;

	public Texture2D TCS;

	public Texture2D ESP;

	public Vector2 dashboardLightsPosition;

	public DashBoard.Docking dashboardLightsDocking;

	public float dashboardLightsDimension = 1f;

	public GameObject digitalSpeedoOnBoard;

	public GameObject digitalGearOnBoard;

	public GameObject tachoMeterNeedleOnBoard;

	public GameObject speedoMeterNeedleOnBoard;

	private TextMesh textMeshSpeed;

	private TextMesh textMeshGear;

	[HideInInspector]
	public bool showGUIDashboard = true;

	[HideInInspector]
	public CarController carController;

	private Drivetrain drivetrain;

	private Rect tachoMeterRect;

	private Rect tachoMeterNeedleRect;

	private Rect speedoMeterRect;

	private Rect speedoMeterNeedleRect;

	private Rect instrumentalPanelRect;

	private Rect gearRect;

	private Rect speedoRect;

	private Vector2 pivot;

	private float speedoMeterVelo;

	private float digitalSpeedoVelo;

	private float factor;

	private float absVelo;

	private int sign = 1;

	private int shift;

	public float tachoMeterNeedleAngle2;

	private float actualtachoMeterNeedleAngle2;

	public float RPMFactor2;

	public Transform tachoMeterNeedleOnBoard2;

	public float boost_gauge_arrow_start;

	public float boost_gauge_arrow_actual;

	public float boost_gauge_factor;

	public Transform boost_gauge_arrow;

	public AxisCarController ax;

	public bool use_double_section_speedometer;

	public int second_section_speed_start;

	public float speedoMeterFactor_first_section;

	public enum Docking
	{
		Left,
		Right
	}

	public enum Unit
	{
		Kmh,
		Mph
	}

	public enum SpeedoMeterType
	{
		RigidBody,
		Wheel
	}
}
