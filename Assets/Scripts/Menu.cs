using System;
using UnityEngine;

public class Menu : MonoBehaviour
{
	private void Start()
	{
		this.ReloadLanguage();
	}

	public void ReloadLanguage()
	{
		this.lang = PlayerPrefs.GetString("Lang", "EN");
		this.EnPanel.SetActive(this.lang == "EN");
		this.RuPanel.SetActive(this.lang == "RU");
		foreach (GameObject gameObject in this.updateButtons)
		{
			BtnControl btnControl = (BtnControl)gameObject.GetComponent(typeof(BtnControl));
			btnControl.UpdateSprite();
		}
		foreach (GameObject gameObject2 in this.LangLabel)
		{
			LangLabel langLabel2 = (LangLabel)gameObject2.GetComponent(typeof(LangLabel));
			langLabel2.UpdateText();
		}
	}

	private string lang;

	public UISprite Header;

	public GameObject EnPanel;

	public GameObject RuPanel;

	public GameObject[] updateButtons;

	public GameObject[] LangLabel;
}
