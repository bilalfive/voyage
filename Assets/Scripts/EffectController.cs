using System;
using UnityEngine;

public class EffectController : MonoBehaviour
{
	private void Update()
	{
		if (QualitySettings.GetQualityLevel() < 3)
		{
			if (this.generate2dReflection)
			{
				this.generate2dReflection.enabled = false;
			}
			if (this.glowEffect)
			{
				this.glowEffect.enabled = false;
			}
			if (this.motionBlur)
			{
				this.motionBlur.enabled = false;
			}
			if (this.colorCorrection)
			{
				this.colorCorrection.enabled = false;
			}
		}
		else
		{
			if (this.generate2dReflection)
			{
				this.generate2dReflection.enabled = true;
			}
			if (this.glowEffect)
			{
				this.glowEffect.enabled = true;
			}
			if (this.motionBlur)
			{
				this.motionBlur.enabled = true;
			}
			if (this.colorCorrection)
			{
				this.colorCorrection.enabled = true;
			}
		}
	}

	public Generate2DReflection generate2dReflection;

	public GlowEffectThreshold_26 glowEffect;

	public MotionBlurEdge motionBlur;

	public global::ColorCorrectionEffect colorCorrection;
}
