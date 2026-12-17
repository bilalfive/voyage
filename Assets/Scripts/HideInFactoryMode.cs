using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class HideInFactoryMode : MonoBehaviour
{
	private void Awake()
	{
		base.gameObject.SetActive(!ObscuredPrefs.GetBool("FactoryMode", false));
	}
}
