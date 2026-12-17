using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class BrabusGetter : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		ObscuredPrefs.SetString("PlayerCar", "Brabus");
		UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
	}
}
