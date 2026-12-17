using System;
using UnityEngine;

public class MenuButton : MonoBehaviour
{
	private void Start()
	{
		if (GameObject.Find("garage"))
		{
			this.garage_ = (garage)GameObject.Find("garage").GetComponent(typeof(garage));
		}
		else if (GameObject.Find("factory"))
		{
			this.factory_ = (factory)GameObject.Find("factory").GetComponent(typeof(factory));
		}
	}

	private void OnClick()
	{
		if (this.garage_)
		{
			this.garage_.ButonClick(this.command);
		}
		else if (this.factory_)
		{
			this.factory_.ButonClick(this.command);
		}
	}

	public string command;

	private garage garage_;

	private factory factory_;
}
