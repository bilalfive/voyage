using System;
using UnityEngine;

[ExecuteInEditMode]
public class Provod : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (this.set)
		{
			this.set = false;
			if (this.UseInOut)
			{
				this.GetPosInTowerInOut();
			}
			else
			{
				this.GetPosInTower();
			}
			this.SetPos(this.start.position, this.end.position);
		}
	}

	private void GetPosInTower()
	{
		this.start = this.tower1.gameObject.transform.Find(this.place);
		this.end = this.tower2.gameObject.transform.Find(this.place);
	}

	private void GetPosInTowerInOut()
	{
		this.start = this.tower1.gameObject.transform.Find(this.place + "_out");
		this.end = this.tower2.gameObject.transform.Find(this.place + "_in");
	}

	private void SetPos(Vector3 start, Vector3 end)
	{
		Vector3 vector = end - start;
		Vector3 position = vector / 2f + start;
		base.transform.position = position;
		base.transform.rotation = Quaternion.FromToRotation(Vector3.forward, vector);
		Vector3 localScale = base.transform.localScale;
		localScale.y = (localScale.x = (localScale.z = vector.magnitude / this.length));
		base.transform.localScale = localScale;
	}

	public float length = 100f;

	public Transform tower1;

	public Transform tower2;

	public string place;

	private Transform start;

	private Transform end;

	public bool set;

	public bool UseInOut = true;
}
