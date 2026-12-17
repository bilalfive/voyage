using System;
using UnityEngine;

public class ExiFPS : MonoBehaviour
{
	private void Start()
	{
		this.timeleft = this.updateInterval;
	}

	private void Update()
	{
		this.timeleft -= Time.deltaTime;
		this.accum += Time.timeScale / Time.deltaTime;
		this.frames++;
		if ((double)this.timeleft <= 0.0)
		{
			this.fps = this.accum / (float)this.frames;
			this.format = string.Format("{0:F2} FPS", this.fps);
			this.timeleft = this.updateInterval;
			this.accum = 0f;
			this.frames = 0;
		}
	}

	private void OnGUI()
	{
		Color color = GUI.color;
		if (this.fps < 16f)
		{
			GUI.color = Color.yellow;
		}
		else if (this.fps < 10f)
		{
			GUI.color = Color.red;
		}
		else
		{
			GUI.color = Color.white;
		}
		GUI.Label(new Rect(this.LabelPosition.x, this.LabelPosition.y, 400f, 100f), this.format);
		GUI.color = color;
	}

	public float updateInterval = 0.5f;

	private float accum;

	private int frames;

	private float timeleft;

	public Vector2 LabelPosition;

	private float fps;

	private string format;
}
