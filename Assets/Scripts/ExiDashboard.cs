using System;
using UnityEngine;

public class ExiDashboard : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		this.lerp1 = (this.dt.rpm - this.min1) / (this.max1 - this.min1);
		this.lerp2 = (this.dt.rpm - this.min2) / (this.max2 - this.min2);
		for (int i = 0; i < this.tacho.Length; i++)
		{
			this.tacho[i].SetActive(1f * (float)i / (float)this.tacho.Length < this.lerp1);
		}
		this.tacho_scale.position = Vector3.Lerp(this.tacho_scale_x0.position, this.tacho_scale_x1.position, this.lerp2);
		this.tacho_scale.rotation = Quaternion.Lerp(this.tacho_scale_x0.rotation, this.tacho_scale_x1.rotation, this.lerp2);
		this.tacho_scale.localScale = Vector3.Lerp(this.tacho_scale_x0.localScale, this.tacho_scale_x1.localScale, this.lerp2);
		this.textMeshBoost.text = this.dt.boost.ToString("F2");
		this.textMeshRPM.text = Mathf.RoundToInt(this.dt.rpm).ToString();
	}

	public Drivetrain dt;

	public GameObject[] tacho;

	public Transform tacho_scale;

	public Transform tacho_scale_x0;

	public Transform tacho_scale_x1;

	public float min1;

	public float max1;

	public float min2;

	public float max2;

	public TextMesh textMeshBoost;

	public TextMesh textMeshRPM;

	private float lerp1;

	private float lerp2;
}
