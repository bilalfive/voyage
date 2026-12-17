using System;
using UnityEngine;
using UnityEngine.Events;

public class MissionMeasure : MonoBehaviour
{
	public void Start()
	{
		this.lang = PlayerPrefs.GetString("Lang", "EN");
		this.AccelButton = GameObject.Find("btnAcceleration");
		this.ab = this.AccelButton.GetComponent<UIButton>();
	}

	public void Init(GameObject playerCar, FactoryMission fmis, FactoryDatabase fdb)
	{
		this.car = playerCar;
		this.dt = (Drivetrain)this.car.GetComponent(typeof(Drivetrain));
		this.fm = fmis;
		this.fd = fdb;
		this.inited = true;
	}

	private void FixedUpdate()
	{
		if (this.inited && this.dt.gear > 1)
		{
			if (Mathf.Abs(this.car.GetComponent<Rigidbody>().velocity.z) > this.result_maxspeed)
			{
				this.result_maxspeed = this.dt.velo * 3.6f;
			}
			if (!this.started && Mathf.Abs(this.car.GetComponent<Rigidbody>().velocity.z) > 0f)
			{
				this.started = true;
				this.start_time = Time.timeSinceLevelLoad;
				this.laSpeed.gameObject.SetActive(true);
				this.laTime.gameObject.SetActive(true);
				this.laWait.gameObject.SetActive(false);
				UIButton uibutton = (UIButton)this.AccelButton.GetComponent(typeof(UIButton));
				uibutton.enabled = true;
				uibutton.defaultColor = new Color(1f, 1f, 1f, 0.313f);
				if (this.mission_start_action != null)
				{
					this.mission_start_action.Invoke();
				}
			}
		}
		if (this.started)
		{
			this.result_maxtime = Time.timeSinceLevelLoad - this.start_time + this.fm.penalty_time;
			this.result_maxspeed = Mathf.Abs(this.dt.velo) * 3.6f;
		}
	}

	private void Update()
	{
		this.UpdateLabels();
	}

	private void OnCollisionEnter(Collision collision)
	{
	}

	private void UpdateLabels()
	{
		if (this.lang == "EN")
		{
			this.laTime.text = "Time: " + this.result_maxtime.ToString(".00 s");
			this.laSpeed.text = "Speed:" + this.result_maxspeed.ToString("0. km/h");
		}
		if (this.lang == "RU")
		{
			this.laTime.text = "Время:" + this.result_maxtime.ToString(".00 с");
			this.laSpeed.text = "Скорость:" + this.result_maxspeed.ToString("0. км/ч");
		}
	}

	public void ReachSpeed()
	{
		this.laSpeed.color = Color.green;
	}

	private bool inited;

	private GameObject car;

	public UILabel laSpeed;

	public UILabel laTime;

	public UILabel laWait;

	private bool started;

	[HideInInspector]
	public float start_time;

	public float result_maxspeed;

	public float result_maxtime;

	private string lang = "EN";

	private Drivetrain dt;

	private GameObject AccelButton;

	private UIButton ab;

	private FactoryMission fm;

	private FactoryDatabase fd;

	public UnityEvent mission_start_action;
}
