using System;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
	private void Start()
	{
		this.curPoint = 0;
		this.SetGoPoint();
		this.startTransition = Time.timeSinceLevelLoad;
		this.pointTransition = this.startTransition;
	}

	private void Update()
	{
		CameraFollow.Flymode flymode = this.mode;
		if (flymode == CameraFollow.Flymode.standard)
		{
			this.pointTransition += this.speed * Time.deltaTime;
			if (this.pointTransition < this.startTransition + 10f)
			{
				base.transform.position = Vector3.Lerp(this.points[this.curPoint].position, this.points[this.goPoint].position, (this.pointTransition - this.startTransition) / 10f);
				base.transform.rotation = Quaternion.Lerp(this.points[this.curPoint].rotation, this.points[this.goPoint].rotation, (this.pointTransition - this.startTransition) / 10f);
			}
			else
			{
				this.startTransition = Time.timeSinceLevelLoad;
				this.pointTransition = this.startTransition;
				this.curPoint++;
				if (this.curPoint > this.points.GetUpperBound(0))
				{
					this.curPoint = 0;
				}
				this.SetGoPoint();
			}
		}
	}

	private void SetGoPoint()
	{
		this.goPoint = this.curPoint + 1;
		if (this.goPoint > this.points.GetUpperBound(0))
		{
			this.goPoint = 0;
		}
	}

	private CameraFollow.Flymode mode;

	public Transform[] points;

	public float speed;

	private int curPoint;

	private int goPoint;

	private float startTransition;

	private float pointTransition;

	private float flyin_starttime;

	private Vector3 fly_start_point;

	private Quaternion fly_start_rot;

	private enum Flymode
	{
		standard,
		fly_to_pt,
		fly_out
	}
}
