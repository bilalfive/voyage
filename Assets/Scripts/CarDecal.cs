using System;
using System.IO;
using UnityEngine;

public class CarDecal : MonoBehaviour
{
	private void Awake()
	{
		string text = Application.persistentDataPath + Path.DirectorySeparatorChar;
		if (base.gameObject.name.Contains("hood"))
		{
			text = text + this.Carname + "_hood.png";
		}
		if (base.gameObject.name.Contains("sides"))
		{
			text = text + this.Carname + "_sides.png";
		}
		if (base.gameObject.name.Contains("back"))
		{
			text = text + this.Carname + "_back.png";
		}
		if (File.Exists(text))
		{
			UnityEngine.Debug.Log(text);
			Texture2D texture2D = TextureLoader.LoadTexture(text, false);
			texture2D.anisoLevel = 4;
			base.gameObject.GetComponent<Renderer>().material.SetTexture("_MainTex", texture2D);
		}
		else
		{
			base.gameObject.SetActive(false);
		}
	}

	private void Update()
	{
	}

	public string Carname;
}
