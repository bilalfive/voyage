using System;
using UnityEngine;

public class SceneOnTrigger : MonoBehaviour
{
	private void OnTriggerEnter()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene(this.scene);
	}

	public string scene;
}
