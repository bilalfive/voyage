using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class SceneTimer : MonoBehaviour
{
	private void Update()
	{
		string @string = PlayerPrefs.GetString("Lang", "EN");
		if (@string == "EN")
		{
			UILabel uilabel = (UILabel)GameObject.Find("Label").GetComponent(typeof(UILabel));
			uilabel.text = "Loading..";
		}
		else
		{
			UILabel uilabel2 = (UILabel)GameObject.Find("Label").GetComponent(typeof(UILabel));
			uilabel2.text = "Загрузка..";
		}
		if (Time.timeSinceLevelLoad > this.PauseTime)
		{
			string name = "highway" + ObscuredPrefs.GetInt("Level", 1).ToString();
			UnityEngine.SceneManagement.SceneManager.LoadScene(name);
		}
	}

	public float PauseTime = 5f;
}
