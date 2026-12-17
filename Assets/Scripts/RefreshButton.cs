using System;
using UnityEngine;

public class RefreshButton : MonoBehaviour
{
	private void OnClick()
	{
		FaderNGUI faderNGUI = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
		faderNGUI.FadeOut(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
	}
}
