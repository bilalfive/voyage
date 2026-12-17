using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class BtnControl : MonoBehaviour
{
	private void Start()
	{
		this.UpdateSprite();
	}

	private void OnClick()
	{
		ObscuredPrefs.SetBool("UseGyro", this.useGyro);
		this.lang = PlayerPrefs.GetString("Lang", "EN");
		this.EnPanel.SetActive(this.lang == "EN");
		this.RuPanel.SetActive(this.lang == "RU");
		this.TimePanel.SetActive(false);
	}

	public void UpdateSprite()
	{
		LangLabel langLabel = (LangLabel)base.transform.Find("Label").gameObject.GetComponent(typeof(LangLabel));
		langLabel.UpdateText();
	}

	private string lang;

	public string sprite_EN;

	public string sprite_RU;

	public bool useGyro;

	public GameObject EnPanel;

	public GameObject RuPanel;

	public GameObject TimePanel;
}
