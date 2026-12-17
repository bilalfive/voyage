using System;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class TOD_ParticleAtTime : MonoBehaviour
{
	protected void Start()
	{
		this.particleComponent = base.GetComponent<ParticleSystem>();
	}

	protected void Update()
	{
		this.particleComponent.emissionRate = this.Emission.Evaluate(TOD_Sky.Instance.Cycle.Hour);
	}

	public AnimationCurve Emission = new AnimationCurve
	{
		keys = new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(12f, 1f),
			new Keyframe(24f, 0f)
		}
	};

	private ParticleSystem particleComponent;
}
