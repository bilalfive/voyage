using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class SelectCarButton : MonoBehaviour
{
	private void OnClick()
	{
		ObscuredPrefs.SetString("PlayerCar", this.setupCar);
		UnityEngine.SceneManagement.SceneManager.LoadScene("menu");
	}

	public string setupCar;
}
