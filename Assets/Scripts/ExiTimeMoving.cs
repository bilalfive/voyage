using System;
using UnityEngine;

public class ExiTimeMoving : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (this.moving)
		{
			float num = (Time.timeSinceLevelLoad - this.start_move_time) / this.trajectory_time;
			int num2 = Mathf.FloorToInt(num * (float)this.trajectory.Length);
			int num3 = num2 + 1;
			if (num2 > this.trajectory.Length - 1)
			{
				num2 = this.trajectory.Length - 1;
			}
			if (num3 > this.trajectory.Length - 1)
			{
				num3 = this.trajectory.Length - 1;
			}
			if (num3 > this.trajectory.Length - 2)
			{
				this.obj.position += this.speed;
			}
			else
			{
				float num4 = this.trajectory_time * (1f * (float)num2 / ((float)this.trajectory.Length * 1f));
				float num5 = this.trajectory_time * (1f * (float)num3 / ((float)this.trajectory.Length * 1f));
				float t = (Time.timeSinceLevelLoad - this.start_move_time - num4) / (num5 - num4);
				this.obj.position = Vector3.Lerp(this.trajectory[num2].position, this.trajectory[num3].position, t);
				this.obj.rotation = Quaternion.Lerp(this.trajectory[num2].rotation, this.trajectory[num3].rotation, t);
				this.speed = this.obj.position - this.last_pos;
				this.last_pos = this.obj.position;
			}
		}
	}

	public void StartMove()
	{
		this.start_move_time = Time.timeSinceLevelLoad;
		this.moving = true;
	}

	public Transform obj;

	public Transform[] trajectory;

	public float trajectory_time;

	private float start_move_time;

	private bool moving;

	public Vector3 speed;

	private Vector3 last_pos;
}
