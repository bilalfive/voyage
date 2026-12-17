using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class BrabusGetScript : MonoBehaviour
{
	private void OnTriggerEnter()
	{
		ObscuredPrefs.SetString("PlayerCar", "Brabus");
		UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
	}
}
