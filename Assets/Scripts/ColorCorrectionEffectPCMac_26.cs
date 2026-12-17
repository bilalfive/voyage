using System;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Color Correction PCMac")]
public class ColorCorrectionEffectPCMac_26 : global::ImageEffectBase
{
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		bool flag = false;
		switch (Application.platform)
		{
		case RuntimePlatform.OSXEditor:
		case RuntimePlatform.OSXPlayer:
		case RuntimePlatform.OSXWebPlayer:
		case RuntimePlatform.OSXDashboardPlayer:
			flag = true;
			break;
		}
		if (flag)
		{
			base.material.SetTexture("_RampTex", this.textureRampMac);
		}
		else
		{
			base.material.SetTexture("_RampTex", this.textureRampPC);
		}
		base.material.SetVector("_RampOffset", new Vector4(this.rampOffsetR, this.rampOffsetG, this.rampOffsetB, 0f));
		Graphics.Blit(source, destination, base.material);
	}

	public Texture textureRampPC;

	public Texture textureRampMac;

	public float rampOffsetR;

	public float rampOffsetG;

	public float rampOffsetB;
}
