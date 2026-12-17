using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class lbResult100kmh : MonoBehaviour
{
	private void Awake()
	{
		this.result_100m = ObscuredPrefs.GetFloat("result_100kmh", 10000f);
		this.result_100kmh_plus_4252 = ObscuredPrefs.GetFloat("result_100kmh_plus_4252", 14252f);
		UnityEngine.Debug.Log(this.result_100m + "+" + this.result_100kmh_plus_4252);
	}

	private void Start()
	{
		string @string = PlayerPrefs.GetString("Lang", "EN");
		bool flag = ObscuredPrefs.GetBool("b_result_100mkh", false);
		if (Mathf.Abs(Mathf.Abs(this.result_100kmh_plus_4252) - Mathf.Abs(this.result_100m) - 4252f) > 5f)
		{
			flag = false;
		}
		string str = ObscuredPrefs.GetFloat("result_100kmh").ToString("00.00");
		if (!flag)
		{
			if (@string == "EN")
			{
				this.SetText("My time: no result yet");
			}
			if (@string == "RU")
			{
				this.SetText("Мое время: пока нет результата");
			}
		}
		else
		{
			if (@string == "EN")
			{
				this.SetText("My time: " + str);
			}
			if (@string == "RU")
			{
				this.SetText("Мое время: " + str);
			}
		}
	}

	private void SetText(string newText)
	{
		UILabel uilabel = (UILabel)base.gameObject.GetComponent(typeof(UILabel));
		uilabel.text = newText;
	}

	private float result_100m;

	private float result_100kmh_plus_4252;
}
