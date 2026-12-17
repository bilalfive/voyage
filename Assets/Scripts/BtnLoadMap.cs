using System;
using UnityEngine;

public class BtnLoadMap : MonoBehaviour
{
	private void OnClick()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene("map");
	}
}
