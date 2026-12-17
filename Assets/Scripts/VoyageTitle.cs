using System;
using UnityEngine;

public class VoyageTitle : MonoBehaviour
{
	private void Start()
	{
		string @string = PlayerPrefs.GetString("Lang", "EN");
		UISprite uisprite = (UISprite)base.gameObject.GetComponent(typeof(UISprite));
		if (@string == "EN")
		{
			uisprite.spriteName = "voyage_en";
		}
		if (@string == "RU")
		{
			uisprite.spriteName = "voyage";
		}
		uisprite.MakePixelPerfect();
	}

	private void Update()
	{
	}
}
