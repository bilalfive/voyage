using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class OptionButton : MonoBehaviour
{
	private void Start()
	{
		int @int = ObscuredPrefs.GetInt(this.KeyName, this.valueDefault);
		if (@int == this.value)
		{
			this.SelectOption();
		}
	}

	private void SelectOption()
	{
		ObscuredPrefs.SetInt(this.KeyName, this.value);
		foreach (Transform transform in this.AllOptions)
		{
			if (transform != this.MyOption)
			{
				transform.gameObject.SetActive(false);
			}
			else
			{
				transform.gameObject.SetActive(true);
			}
		}
	}

	private void OnClick()
	{
		this.SelectOption();
	}

	public string KeyName;

	public int value;

	public Transform[] AllOptions;

	public Transform MyOption;

	public int valueDefault;
}
