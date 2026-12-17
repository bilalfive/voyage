using System;
using UnityEngine;

public class BtnReloadScene : MonoBehaviour
{
	private void OnClick()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene(this.sceneName);
	}

	public string sceneName;
}
