using System;
using UnityEngine;

public class BtnTimeSelMode : MonoBehaviour
{
	private void OnClick()
	{
		string @string = PlayerPrefs.GetString("Lang", "EN");
		if (@string == "EN")
		{
			this.EnPanel.SetActive(!this.showOptions);
		}
		if (@string == "RU")
		{
			this.RuPanel.SetActive(!this.showOptions);
		}
		this.OptionsPanel.SetActive(this.showOptions);
	}

	public GameObject EnPanel;

	public GameObject RuPanel;

	public GameObject OptionsPanel;

	public bool showOptions;
}
