using System;
using UnityEngine;

public class DecalsDB : MonoBehaviour
{
	private void Awake()
	{
		foreach (DecalDescription decalDescription in this.decals)
		{
			decalDescription.CheckDefaultData();
		}
	}

	public DecalDescription[] decals;
}
