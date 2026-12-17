using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;
using UnityEngine.Events;

public class FactoryMission : MonoBehaviour
{
	private void Start()
	{
		UnityEngine.Debug.Log("FactoryMission.Start");
		this.mission_Number = ObscuredPrefs.GetInt("FactoryMission", 0);
		this.arrow = base.transform.Find("arrow_mission");
		this.database = (FactoryDatabase)GameObject.Find("FactoryDatabase").GetComponent(typeof(FactoryDatabase));
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Factory/MissionMeasure"));
		gameObject.name = "MissionMeasure";
		this.mm = gameObject.GetComponent<MissionMeasure>();
		this.hw = GameObject.Find("highway").GetComponent<Highway>();
		this.mm.Init(this.hw.car, this, this.database);
		this.nodes[0].gameObject.SetActive(true);
		if (base.gameObject.GetComponent(typeof(ExiWeather)))
		{
			ExiWeather @object = (ExiWeather)base.gameObject.GetComponent(typeof(ExiWeather));
			this.mm.mission_start_action.AddListener(new UnityAction(@object.Activate));
		}
	}

	private void Update()
	{
		if (this.completed || this.failed)
		{
			return;
		}
		switch (this.database.missions[this.mission_Number].target.missionTarget)
		{
		case MissionTarget.fmTarget.fmTime:
			if (!this.completed && this.CurrentNode == this.nodes.Length && this.mm.result_maxtime <= this.database.missions[this.mission_Number].target.valueTime)
			{
				UnityEngine.Debug.Log("hey, need time:" + this.database.missions[this.mission_Number].target.valueTime.ToString());
				UnityEngine.Debug.Log("hey, your time:" + this.mm.result_maxtime.ToString());
				this.CompleteMission();
			}
			if (!this.completed && !this.failed && this.mm.result_maxtime >= this.database.missions[this.mission_Number].target.valueTime + 2f && !this.failed)
			{
				this.MissionFailed();
			}
			break;
		case MissionTarget.fmTarget.fmSpeed:
			if (this.mm.result_maxspeed >= this.database.missions[this.mission_Number].target.valueSpeed && this.mm.result_maxtime <= this.database.missions[this.mission_Number].target.valueTime && !this.completed)
			{
				this.CompleteMission();
			}
			if (!this.completed && this.mm.result_maxtime >= this.database.missions[this.mission_Number].target.valueTime + 2f && !this.failed)
			{
				this.MissionFailed();
			}
			break;
		case MissionTarget.fmTarget.fmMaxSpeedOnWay:
			if (Mathf.RoundToInt(this.mm.result_maxspeed) >= Mathf.RoundToInt(this.database.missions[this.mission_Number].target.valueSpeed))
			{
				this.speed_reached = true;
				this.mm.ReachSpeed();
			}
			if (!this.completed && this.CurrentNode == this.nodes.Length)
			{
				if (this.speed_reached)
				{
					this.CompleteMission();
				}
				else if (!this.failed)
				{
					this.MissionFailed();
				}
			}
			break;
		}
	}

	public void HitPenaltyCone()
	{
		this.database.gameObject.transform.Find("cone_penalty_sound").GetComponent<AudioSource>().Play();
		this.penalty_time += 3f;
	}

	public void CompleteNode(Transform Completed_node)
	{
		if (this.CurrentNode == int.Parse(Completed_node.gameObject.name))
		{
			UnityEngine.Debug.Log("hahaah");
			this.SetActiveNode(this.CurrentNode, false);
			this.CurrentNode++;
			if (this.CurrentNode < this.nodes.Length)
			{
				this.SetActiveNode(this.CurrentNode, true);
			}
			this.database.gameObject.transform.Find("cone_complete_sound").GetComponent<AudioSource>().Play();
		}
	}

	private void SetUILabelText(string label, string text)
	{
		((UILabel)GameObject.Find(label).GetComponent(typeof(UILabel))).text = text;
	}

	private void CompleteMission()
	{
		this.completed = true;
		this.mission_Number++;
		if (this.mission_Number == 15)
		{
			ObscuredPrefs.SetBool("WtccOpened", true);
		}
		this.hw.ShowCompleteFactoryMission();
		ButtonAction buttonAction = (ButtonAction)GameObject.Find("InfoContinue").GetComponent(typeof(ButtonAction));
		buttonAction.action.AddListener(new UnityAction(this.ExitToFactory));
		ObscuredPrefs.SetInt("FactoryMission", this.mission_Number);
	}

	public void MissionFailed()
	{
		if (!this.completed)
		{
			this.failed = true;
			this.hw.ShowMissionFailed();
		}
	}

	private void SetActiveNode(int node, bool active)
	{
		base.gameObject.transform.Find(node.ToString()).gameObject.SetActive(active);
	}

	private void ExitToFactory()
	{
		FaderNGUI faderNGUI = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
		faderNGUI.FadeOut("factory");
	}

	public Transform[] nodes;

	public int CurrentNode = -1;

	public float time_from_begin;

	public float penalty_time;

	public Transform arrow;

	private FactoryDatabase database;

	private int mission_Number;

	private MissionMeasure mm;

	private bool completed;

	private bool failed;

	private Highway hw;

	private bool speed_reached;
}
