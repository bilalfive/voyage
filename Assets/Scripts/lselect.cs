using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class lselect : MonoBehaviour
{
	private void Start()
	{
		this.gameCompleted = (ObscuredPrefs.GetInt("GameCompleted", 0) == 1);
		base.gameObject.SetActive(this.gameCompleted);
		string @string = PlayerPrefs.GetString("Lang", "EN");
		UISprite uisprite = (UISprite)base.gameObject.GetComponent(typeof(UISprite));
		if (@string == "EN")
		{
			uisprite.spriteName = "lselect_en";
		}
		if (@string == "RU")
		{
			uisprite.spriteName = "lselect_ru";
		}
		uisprite.MakePixelPerfect();
	}

	private void Update()
	{
	}

	private bool gameCompleted;
}
