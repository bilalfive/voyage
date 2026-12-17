using System;
using UnityEngine;

public class BackButton : MonoBehaviour
{
	private void OnClick()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene("menu");
	}
}
