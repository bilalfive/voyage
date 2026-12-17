using System;
using UnityEngine;

public class Heli_flyout : MonoBehaviour
{
	private void Start()
	{
		this.tr = base.transform;
		this.sky = (TOD_Sky)GameObject.Find("Sky").GetComponent(typeof(TOD_Sky));
		this.mm = (MissionMeasure)GameObject.Find("MissionMeasure").GetComponent(typeof(MissionMeasure));
	}

	private void Update()
	{
		if (this.mm.result_maxtime > 10f)
		{
			this.tr.position = this.tr.position + Vector3.up * Time.deltaTime * 0.3f;
		}
	}

	private Transform tr;

	private float flytime;

	private TOD_Sky sky;

	private MissionMeasure mm;
}
