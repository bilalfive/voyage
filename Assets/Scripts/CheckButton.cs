using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class CheckButton : MonoBehaviour
{
	private void Start()
	{
		if (this.useInt)
		{
			this.ivalue = ObscuredPrefs.GetInt(this.KeyName, this.defaultValue);
		}
		else
		{
			this.value = ObscuredPrefs.GetBool(this.KeyName, false);
		}
		this.ShowValue();
	}

	private void OnClick()
	{
		if (this.useInt)
		{
			if (this.ivalue == 0)
			{
				this.ivalue = 1;
			}
			else
			{
				this.ivalue = 0;
			}
			ObscuredPrefs.SetInt(this.KeyName, this.ivalue);
		}
		else
		{
			this.value = !this.value;
			ObscuredPrefs.SetBool(this.KeyName, this.value);
		}
		this.ShowValue();
	}

	private void ShowValue()
	{
		if (this.useInt)
		{
			if (this.ivalue == 1)
			{
				this.CheckMark.gameObject.SetActive(true);
			}
			else
			{
				this.CheckMark.gameObject.SetActive(false);
			}
		}
		else
		{
			this.CheckMark.gameObject.SetActive(this.value);
		}
	}

	public string KeyName;

	private bool value;

	private int ivalue;

	public Transform CheckMark;

	public bool useInt;

	public int defaultValue;
}
