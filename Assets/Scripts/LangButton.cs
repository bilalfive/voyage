using System;
using UnityEngine;

public class LangButton : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnClick()
	{
		PlayerPrefs.SetString("Lang", this.lang);
		UnityEngine.SceneManagement.SceneManager.LoadScene("garage");
	}

	public string lang;
}
