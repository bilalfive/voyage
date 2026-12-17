using System;
using UnityEngine;

public class BtnMenuCarSelect : MonoBehaviour
{
	private void OnClick()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene("carselect");
	}
}
