using System;
using UnityEngine;

public class BtnFromLang : MonoBehaviour
{
	private void Start()
	{
		this.lang = PlayerPrefs.GetString("Lang", "EN");
		base.gameObject.SetActive(this.lang == this.usedLang);
	}

	private string lang;

	public string usedLang;
}
