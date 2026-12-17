using System;
using UnityEngine;

public class PauseButton : MonoBehaviour
{
	private void OnClick()
	{
		this.MenuPanel.SetActive(!this.MenuPanel.activeSelf);
	}

	public GameObject MenuPanel;
}
