using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class factory : MonoBehaviour
{
	private void Start()
	{
		this.mission = ObscuredPrefs.GetInt("FactoryMission", 0);
		this.gameCompleted = (PlayerPrefs.GetInt("GameCompleted", 0) == 1);
		this.lang = PlayerPrefs.GetString("Lang", "EN");
		this.cam = GameObject.Find("Cam").transform;
		this.camPos = GameObject.Find("CamPos").transform;
		this.CarStartPos = GameObject.Find("CarPos").transform;
		this.CamPivot = GameObject.Find("CamPivot").transform;
		this.AccelForce = PlayerPrefs.GetFloat("AccelForce", 0.5f);
		ObscuredPrefs.SetBool("FactoryMode", true);
		if (GameObject.Find("StatusLabel1"))
		{
			UILabel uilabel = (UILabel)GameObject.Find("StatusLabel1").GetComponent(typeof(UILabel));
			uilabel.text = "Пройдено: " + Mathf.RoundToInt(100f * (float)this.mission / 15f) + "%";
		}
		if (GameObject.Find("StatusLabel2"))
		{
			UILabel uilabel2 = (UILabel)GameObject.Find("StatusLabel2").GetComponent(typeof(UILabel));
			uilabel2.text = "Completed: " + Mathf.RoundToInt(100f * (float)this.mission / 15f) + "%";
		}
	}

	private void Update()
	{
		if (UnityEngine.Input.GetKey(KeyCode.W))
		{
			this.dy += 1f;
		}
		if (UnityEngine.Input.GetKey(KeyCode.S))
		{
			this.dy -= 1f;
		}
		if (UnityEngine.Input.GetKey(KeyCode.A))
		{
			this.dx -= 1f;
		}
		if (UnityEngine.Input.GetKey(KeyCode.D))
		{
			this.dx += 1f;
		}
		foreach (Touch touch in Input.touches)
		{
			if (Mathf.Abs(this.dx) < Mathf.Abs(touch.deltaPosition.x))
			{
				this.dx = touch.deltaPosition.x;
			}
			if (Mathf.Abs(this.dy) < Mathf.Abs(touch.deltaPosition.y))
			{
				this.dy = touch.deltaPosition.y;
			}
		}
		if (Mathf.Abs(this.dx) < 0.001f)
		{
			this.CamPivot.Rotate(0f, 3f * Time.deltaTime, 0f, Space.World);
		}
		else
		{
			this.CamPivot.Rotate(0f, 7f * this.dx * Time.deltaTime, 0f, Space.World);
		}
		this.y = this.camPos.position.y;
		if (this.dy < 0f && this.y < 4f)
		{
			this.CamPivot.Rotate(-7f * this.dy * Time.deltaTime, 0f, 0f, Space.Self);
		}
		if (this.dy > 0f && this.y > 1.2f)
		{
			this.CamPivot.Rotate(-7f * this.dy * Time.deltaTime, 0f, 0f, Space.Self);
		}
		this.SetCamPos();
		this.dx *= 1f - Time.deltaTime * 2f;
		this.dy *= 1f - Time.deltaTime * 2f;
	}

	private void SetCamPos()
	{
		this.y = this.camPos.position.y;
		if (this.y < -1.3f)
		{
			this.y = -1.3f;
		}
		if (this.y > 6f)
		{
			this.y = 6f;
		}
		this.cam.position = new Vector3(this.camPos.position.x, this.y, this.camPos.position.z);
		this.cam.transform.forward = this.CamPivot.position - this.cam.position;
	}

	public void ButonClick(string command)
	{
		if (command == "start")
		{
			FaderNGUI faderNGUI = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
			faderNGUI.FadeOut(this.fDb.missions[this.mission].level);
		}
		if (command == "options")
		{
			this.SwitchMode(factory.FactoryMode.Options);
		}
		if (command == "console")
		{
			this.SwitchMode(factory.FactoryMode.Console);
		}
		if (command == "polygon")
		{
			ObscuredPrefs.SetBool("FactoryMode", false);
			FaderNGUI faderNGUI2 = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
			faderNGUI2.FadeOut("polygon");
		}
		if (command == "back")
		{
			this.SwitchMode(factory.FactoryMode.Menu);
		}
		if (command == "exit")
		{
			if (this.mode == factory.FactoryMode.Console)
			{
				this.SwitchMode(factory.FactoryMode.Menu);
			}
			else
			{
				FaderNGUI faderNGUI3 = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
				ObscuredPrefs.SetBool("FactoryMode", false);
				faderNGUI3.FadeOut("garage");
			}
		}
		if (command == "VK")
		{
			Application.OpenURL("http://vk.com/voyage4");
		}
		if (command == "Youtube")
		{
			Application.OpenURL("https://www.youtube.com/user/ExistageOfficial");
		}
		if (command == "existage")
		{
			Application.OpenURL("http://www.existage.com");
		}
		if (command == "twitter")
		{
			Application.OpenURL("https://twitter.com/existage");
		}
	}

	private void SwitchMode(factory.FactoryMode newMode)
	{
		if (this.mode != newMode)
		{
			switch (newMode)
			{
			case factory.FactoryMode.Menu:
				this.SetGUIConfig(true, true, false, false, false, false, false, false, false);
				break;
			case factory.FactoryMode.Options:
				this.SetGUIConfig(false, false, false, false, true, false, false, false, false);
				break;
			case factory.FactoryMode.Console:
				this.SetGUIConfig(false, false, false, false, false, false, false, true, false);
				break;
			}
			this.mode = newMode;
			this.trLbSteer.gameObject.SetActive(this.mode == factory.FactoryMode.Menu);
		}
	}

	private void SetGUIConfig(bool bCaption, bool bMenu, bool bMap, bool bCarSpecs, bool bOptionsPnl, bool bBack, bool bLeadersPanel, bool bConsole, bool bMessage)
	{
		this.trCaption.gameObject.SetActive(bCaption);
		this.trMenu.gameObject.SetActive(bMenu);
		this.trOptionsPnl.gameObject.SetActive(bOptionsPnl);
		this.trBackButton.gameObject.SetActive(bBack);
		this.trConsole.gameObject.SetActive(bConsole);
	}

	private string lang;

	private bool gameCompleted;

	private int lev;

	private string CarName;

	private float LastSwitchModeTime;

	public string[] CarNames;

	public factory.FactoryMode mode;

	public GameObject car;

	private Transform cam;

	private Transform camPos;

	private Transform CarStartPos;

	private Transform CamPivot;

	private float dx;

	private float dy;

	private float y;

	public Transform trCaption;

	public Transform trMenu;

	public Transform trOptionsPnl;

	public Transform trBackButton;

	public Transform trConsole;

	public Transform trLbSteer;

	public UISlider Accel_controller;

	private float AccelForce;

	private Upgradable u;

	private bool M5Opened;

	private int mission;

	public FactoryDatabase fDb;

	public enum FactoryMode
	{
		Menu,
		Options,
		Info,
		Console
	}
}
