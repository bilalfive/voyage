using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;
using UnityEngine.UI;

public class ExiLeaderboard : MonoBehaviour
{
	private void Start()
	{
		this.label_guid.text = ExiLeaderboard.GetUniqueIdentifier();
		this.lang = ObscuredPrefs.GetString("Lang", "EN");
		this.password = ObscuredPrefs.GetString("password", string.Empty);
		this.user = ObscuredPrefs.GetString("user", string.Empty);
		if (ObscuredPrefs.GetBool("b_result_100mkh", false))
		{
			this.result = ObscuredPrefs.GetFloat("result_100kmh", 100f);
			this.rs = this.result.ToString();
			if (this.lang == "EN")
			{
				this.result_label.text = "My Best result:" + this.result.ToString();
			}
			if (this.lang == "RU")
			{
				this.result_label.text = "Мой результат:" + this.result.ToString();
			}
		}
		string @string = ObscuredPrefs.GetString("playername", string.Empty);
		if (@string.Length > 0)
		{
			this.myName.text = @string;
		}
		else
		{
			if (this.lang == "EN")
			{
				this.myName.text = "Enter you name here";
			}
			if (this.lang == "RU")
			{
				this.myName.text = "Введите ваше имя";
			}
		}
		this.Refresh();
	}

	private void Update()
	{
		if (this.myName.text == "Enter you name here" || this.myName.text == "Введите ваше имя")
		{
			this.publish_text.color = Color.grey;
		}
		else
		{
			this.publish_text.color = Color.green;
		}
	}

	public void Refresh()
	{
		base.StartCoroutine(this.controller.GetScores(this.temp_text, this.user, this.password, this.from, new Action(this.SplitString)));
	}

	public void SplitString()
	{
		for (int i = 0; i < this.leaders.Length; i++)
		{
			this.leaders[i].text = string.Empty;
		}
		for (int j = 0; j < this.results.Length; j++)
		{
			this.results[j].text = string.Empty;
		}
		this.temp_array = this.temp_text.text.Split(this.separators, StringSplitOptions.RemoveEmptyEntries);
		for (int k = 0; k < this.temp_array.Length / 2; k++)
		{
			this.leaders[k].text = this.temp_array[k];
		}
		for (int l = 0; l < this.temp_array.Length / 2; l++)
		{
			this.results[l].text = this.temp_array[l + Mathf.RoundToInt((float)(this.temp_array.Length / 2))];
		}
	}

	public void Down()
	{
		this.from++;
		this.Refresh();
	}

	public void Up()
	{
		if (this.from > 0)
		{
			this.from--;
		}
		this.Refresh();
	}

	public void Publish()
	{
		if (this.myName.text.Contains("|||") || this.myName.text.Trim().Length < 3)
		{
			return;
		}
		if (!(this.myName.text == "Enter you name here") && !(this.myName.text == "Введите ваше имя"))
		{
			if (this.result.ToString() == this.rs)
			{
				base.StartCoroutine(this.controller.PostScores(this.myName.text, this.result, this.label_guid.text));
			}
		}
	}

	public void ExitScene()
	{
		if (!(this.myName.text == "Enter you name here") && !(this.myName.text == "Введите ваше имя"))
		{
			ObscuredPrefs.SetString("playername", this.myName.text);
		}
		UnityEngine.SceneManagement.SceneManager.LoadScene("garage");
	}

	public static string GetUniqueIdentifier()
	{
		return (SystemInfo.deviceModel + SystemInfo.deviceName + SystemInfo.graphicsDeviceName + SystemInfo.deviceUniqueIdentifier).Replace("&", string.Empty).Replace(" ", string.Empty);
	}

	public ExiServer controller;

	public Text text;

	public int from;

	public InputField myName;

	public float result;

	public string rs;

	public Text result_label;

	private string lang;

	public Text publish_text;

	public Text[] leaders;

	public Image[] images;

	public Text[] results;

	public Text temp_text;

	public string[] temp_array;

	public string[] separators;

	public Text label_guid;

	public string user;

	public string password;
}
