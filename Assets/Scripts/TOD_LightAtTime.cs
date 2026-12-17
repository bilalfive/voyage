using System;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class TOD_LightAtTime : MonoBehaviour
{
	protected void Start()
	{
		this.lightComponent = base.GetComponent<Light>();
	}

	protected void Update()
	{
		this.lightComponent.intensity = this.Intensity.Evaluate(TOD_Sky.Instance.Cycle.Hour);
		this.lightComponent.enabled = (this.lightComponent.intensity > 0f);
	}

	public AnimationCurve Intensity = new AnimationCurve
	{
		keys = new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(12f, 1f),
			new Keyframe(24f, 0f)
		}
	};

	private Light lightComponent;
}
