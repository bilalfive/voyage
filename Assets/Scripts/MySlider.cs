using System;
using UnityEngine;

public class MySlider : MonoBehaviour
{
	public void SetCurrentPercent()
	{
		UnityEngine.Debug.Log(this.slider.value);
		PlayerPrefs.SetFloat(this.key, this.slider.value);
	}

	public string key;

	public UISlider slider;
}
