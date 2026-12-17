using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class Measure : MonoBehaviour
{
	public void Start()
	{
		this.lang = PlayerPrefs.GetString("Lang", "EN");
	}

	public void Init(GameObject playerCar)
	{
		this.car = playerCar;
		this.dt = (Drivetrain)this.car.GetComponent(typeof(Drivetrain));
		this.inited = true;
	}

	private void FixedUpdate()
	{
		if (this.inited && this.car.GetComponent<Rigidbody>().velocity.z > 0f && this.dt.gear > 1)
		{
			if (Mathf.Abs(this.car.GetComponent<Rigidbody>().velocity.z) > this.result_maxspeed)
			{
				this.result_maxspeed = this.car.GetComponent<Rigidbody>().velocity.z;
			}
			if (!this.started && Mathf.Abs(this.car.GetComponent<Rigidbody>().velocity.z) > 0f)
			{
				this.started = true;
				this.start_time = Time.timeSinceLevelLoad;
				this.la100kmh.gameObject.SetActive(true);
				this.la150kmh.gameObject.SetActive(true);
				this.la200kmh.gameObject.SetActive(true);
				this.laMaxSpeed.gameObject.SetActive(true);
				this.la400m.gameObject.SetActive(true);
				this.la1000m.gameObject.SetActive(true);
				this.laWait.gameObject.SetActive(false);
				UIButton uibutton = (UIButton)this.AccelButton.GetComponent(typeof(UIButton));
				uibutton.enabled = true;
				uibutton.defaultColor = Color.white;
			}
		}
		if (this.started)
		{
			if (this.car.transform.position.z < 400f)
			{
				this.result_400m = Time.timeSinceLevelLoad - this.start_time;
			}
			if (this.car.transform.position.z < 1000f)
			{
				this.result_1000m = Time.timeSinceLevelLoad - this.start_time;
			}
			if (!this.score100kmh)
			{
				this.result_100kmh = Time.timeSinceLevelLoad - this.start_time;
			}
			if (!this.score150kmh)
			{
				this.result_150kmh = Time.timeSinceLevelLoad - this.start_time;
			}
			if (!this.score200kmh)
			{
				this.result_200kmh = Time.timeSinceLevelLoad - this.start_time;
			}
			this.result_maxspeed = Mathf.Abs(this.car.GetComponent<Rigidbody>().velocity.z) * 3.6f;
		}
	}

	private void Update()
	{
		this.UpdateLabels();
		if (Mathf.Abs(this.car.GetComponent<Rigidbody>().velocity.z) > 27.77f && !this.score100kmh)
		{
			this.score100kmh = true;
			this.SubmitScore100kmh();
		}
		if (Mathf.Abs(this.car.GetComponent<Rigidbody>().velocity.z) > 41.655f && !this.score150kmh)
		{
			this.score150kmh = true;
		}
		if (Mathf.Abs(this.car.GetComponent<Rigidbody>().velocity.z) > 55.54f && !this.score200kmh)
		{
			this.score200kmh = true;
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene("menu");
	}

	private void UpdateLabels()
	{
		if (this.lang == "EN")
		{
			this.la100kmh.text = "Accel 0-100km/h:" + this.result_100kmh.ToString(".00 s");
			this.la150kmh.text = "Accel 0-150km/h:" + this.result_150kmh.ToString(".00 s");
			this.la200kmh.text = "Accel 0-200km/h:" + this.result_200kmh.ToString(".00 s");
			this.laMaxSpeed.text = "Max Speed:" + this.result_maxspeed.ToString("0. km/h");
			this.la400m.text = "Time 0-400m:" + this.result_400m.ToString(".00 s");
			this.la1000m.text = "Time 0-1000m:" + this.result_1000m.ToString(".00 s");
		}
		if (this.lang == "RU")
		{
			this.la100kmh.text = "Разгон 0-100км/ч:" + this.result_100kmh.ToString(".00 с");
			this.la150kmh.text = "Разгон 0-150км/ч:" + this.result_150kmh.ToString(".00 с");
			this.la200kmh.text = "Разгон 0-200км/ч:" + this.result_200kmh.ToString(".00 с");
			this.laMaxSpeed.text = "Макс. скорость:" + this.result_maxspeed.ToString("0. км/ч");
			this.la400m.text = "Время 0-400м:" + this.result_400m.ToString(".00 с");
			this.la1000m.text = "Время 0-1000м:" + this.result_1000m.ToString(".00 с");
		}
	}

	private void SubmitScore100kmh()
	{
		float num = ObscuredPrefs.GetFloat("result_100kmh", 1000000f);
		if (num < 3f)
		{
			num = 1000000f;
		}
		float @float = ObscuredPrefs.GetFloat("result_100kmh_plus_4252", -1f);
		if (num > this.result_100kmh || @float == -1f)
		{
			ObscuredPrefs.SetFloat("result_100kmh", this.result_100kmh);
			ObscuredPrefs.SetBool("b_result_100mkh", true);
			ObscuredPrefs.SetFloat("result_100kmh_plus_4252", this.result_100kmh + 4252f);
			ObscuredPrefs.Save();
		}
	}

	private bool inited;

	private GameObject car;

	public UILabel laMaxSpeed;

	public UILabel la1000m;

	public UILabel la400m;

	public UILabel la100kmh;

	public UILabel la150kmh;

	public UILabel la200kmh;

	public UILabel laWait;

	private float result_maxspeed;

	private float result_1000m;

	private float result_400m;

	private float result_100kmh;

	private float result_150kmh;

	private float result_200kmh;

	private bool started;

	private float start_time;

	private string lang = "EN";

	private bool score100kmh;

	private bool score150kmh;

	private bool score200kmh;

	private Drivetrain dt;

	public GameObject AccelButton;
}
