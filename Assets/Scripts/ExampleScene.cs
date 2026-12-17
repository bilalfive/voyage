using System;
using System.IO;
using UnityEngine;

public class ExampleScene : MonoBehaviour
{
	private void Start()
	{
		this.s = Path.DirectorySeparatorChar;
		this.PathOnMobile = Application.persistentDataPath + this.s;
		string pathOnMobile = this.PathOnMobile;
		this.debugString = "APK Path:" + Application.dataPath + "\n";
		this.debugString = this.debugString + "APP Data Path:" + Application.persistentDataPath + "\n";
		string text = this.debugString;
		this.debugString = string.Concat(new string[]
		{
			text,
			"Start.. Try load:",
			pathOnMobile,
			this.FilePath,
			".obj"
		});
		this.model = OBJLoader.LoadOBJFile(pathOnMobile + this.FilePath + ".obj");
		if (this.model)
		{
			this.debugString += "\nobject loaded ok";
		}
		if (!this.model)
		{
			this.debugString += "\nobject not loaded";
		}
		this.mtls = OBJLoader.LoadMTLFile(pathOnMobile + this.FilePath + ".mtl");
		foreach (object obj in this.model.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.gameObject.GetComponent<Renderer>())
			{
				foreach (Material material in this.mtls)
				{
					if (material.name == transform.GetComponent<Renderer>().material.name)
					{
					}
				}
			}
		}
		OBJLoader.searchPaths = new string[]
		{
			"/media/v4/"
		};
		this.model.transform.position = Vector3.zero;
		this.model.name = "model";
	}

	private void Update()
	{
		if (this.model)
		{
			this.model.transform.RotateAround(Vector3.up, Time.deltaTime * 1f);
		}
	}

	private void OnGUI()
	{
		GUI.Label(new Rect(0f, 0f, 1000f, 600f), this.debugString);
	}

	private string FilePath = "wheel_2101";

	private string PathOnMobile;

	private string PathOnPC = "F:/works/ObjOnMobile/Assets/Models/Wheel/";

	public Material[] mtls;

	private string debugString;

	private char s;

	private GameObject model;
}
