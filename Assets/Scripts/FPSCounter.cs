using System;
using UnityEngine;

[Serializable]
public class FPSCounter : MonoBehaviour
{
	public FPSCounter()
	{
		this.updateInterval = 1f;
		this.fps = 15f;
	}

	public virtual void Start()
	{
		this.timeleft = this.updateInterval;
		this.lastSample = (double)Time.realtimeSinceStartup;
	}

	public virtual float GetFPS()
	{
		return this.fps;
	}

	public virtual bool HasFPS()
	{
		return this.gotIntervals > 2;
	}

	public virtual void Update()
	{
		this.frames++;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		double num = (double)realtimeSinceStartup - this.lastSample;
		this.lastSample = (double)realtimeSinceStartup;
		this.timeleft = (float)((double)this.timeleft - num);
		this.accum = (float)((double)this.accum + (double)1f / num);
		if (this.timeleft <= (float)0)
		{
			this.fps = this.accum / (float)this.frames;
			this.timeleft = this.updateInterval;
			this.accum = (float)0;
			this.frames = 0;
			this.gotIntervals++;
		}
	}

	public virtual void OnGUI()
	{
		GUI.Box(new Rect((float)(Screen.width - 60), (float)(Screen.height - 30), (float)50, (float)20), this.fps.ToString("f2"));
	}

	public virtual void Main()
	{
	}

	public float updateInterval;

	private float accum;

	private int frames;

	private float timeleft;

	private float fps;

	private double lastSample;

	private int gotIntervals;
}
