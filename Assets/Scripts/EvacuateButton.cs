using System;
using UnityEngine;

public class EvacuateButton : MonoBehaviour
{
	private void OnClick()
	{
		Highway highway = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		highway.RestorePlayer();
	}
}
