using System;
using UnityEngine;

public class ButtonExitBeach : MonoBehaviour
{
	private void OnClick()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene("carselect");
	}
}
