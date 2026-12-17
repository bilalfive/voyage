using System;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Displacement/Twirl")]
public class TwirlEffect : global::ImageEffectBase
{
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		global::ImageEffects.RenderDistortion(base.material, source, destination, this.angle, this.center, this.radius);
	}

	public Vector2 radius = new Vector2(0.3f, 0.3f);

	public float angle = 50f;

	public Vector2 center = new Vector2(0.5f, 0.5f);
}
