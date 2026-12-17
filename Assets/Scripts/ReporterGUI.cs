using System;
using UnityEngine;

public class ReporterGUI : MonoBehaviour
{
	private void Awake()
	{
		this.reporter = base.gameObject.GetComponent<Reporter>();
	}

	private void OnGUI()
	{
		this.reporter.OnGUIDraw();
	}

	private Reporter reporter;
}
