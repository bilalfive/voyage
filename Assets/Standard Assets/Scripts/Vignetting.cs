using System;
using UnityEngine;

[AddComponentMenu("Image Effects/Camera/Vignette and Chromatic Aberration")]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
[Serializable]
public class Vignetting : PostEffectsBase
{
	public Vignetting()
	{
		this.mode = Vignetting.AberrationMode.Simple;
		this.intensity = 0.375f;
		this.chromaticAberration = 0.2f;
		this.axialAberration = 0.5f;
		this.blurSpread = 0.75f;
		this.luminanceDependency = 0.25f;
		this.blurDistance = 2.5f;
	}

	public override bool CheckResources()
	{
		this.CheckSupport(false);
		this.vignetteMaterial = this.CheckShaderAndCreateMaterial(this.vignetteShader, this.vignetteMaterial);
		this.separableBlurMaterial = this.CheckShaderAndCreateMaterial(this.separableBlurShader, this.separableBlurMaterial);
		this.chromAberrationMaterial = this.CheckShaderAndCreateMaterial(this.chromAberrationShader, this.chromAberrationMaterial);
		if (!this.isSupported)
		{
			this.ReportAutoDisable();
		}
		return this.isSupported;
	}

	public  void OnRenderImage(RenderTexture source, RenderTexture destination)
{
	if (!CheckResources())
	{
		Graphics.Blit(source, destination);
		return;
	}
	int width = source.width;
	int height = source.height;
	bool num = Mathf.Abs(blur) > 0f;
	if (!num)
	{
		num = Mathf.Abs(intensity) > 0f;
	}
	bool flag = num;
	float num2 = 1f * (float)width / (1f * (float)height);
	float num3 = 0.001953125f;
	RenderTexture renderTexture = null;
	RenderTexture renderTexture2 = null;
	RenderTexture renderTexture3 = null;
	if (flag)
	{
		renderTexture = RenderTexture.GetTemporary(width, height, 0, source.format);
		if (!(Mathf.Abs(blur) <= 0f))
		{
			renderTexture2 = RenderTexture.GetTemporary(width / 2, height / 2, 0, source.format);
			Graphics.Blit(source, renderTexture2, chromAberrationMaterial, 0);
			for (int i = 0; i < 2; i++)
			{
				separableBlurMaterial.SetVector("offsets", new Vector4(0f, blurSpread * num3, 0f, 0f));
				renderTexture3 = RenderTexture.GetTemporary(width / 2, height / 2, 0, source.format);
				Graphics.Blit(renderTexture2, renderTexture3, separableBlurMaterial);
				RenderTexture.ReleaseTemporary(renderTexture2);
				separableBlurMaterial.SetVector("offsets", new Vector4(blurSpread * num3 / num2, 0f, 0f, 0f));
				renderTexture2 = RenderTexture.GetTemporary(width / 2, height / 2, 0, source.format);
				Graphics.Blit(renderTexture3, renderTexture2, separableBlurMaterial);
				RenderTexture.ReleaseTemporary(renderTexture3);
			}
		}
		vignetteMaterial.SetFloat("_Intensity", intensity);
		vignetteMaterial.SetFloat("_Blur", blur);
		vignetteMaterial.SetTexture("_VignetteTex", renderTexture2);
		Graphics.Blit(source, renderTexture, vignetteMaterial, 0);
	}
	chromAberrationMaterial.SetFloat("_ChromaticAberration", chromaticAberration);
	chromAberrationMaterial.SetFloat("_AxialAberration", axialAberration);
	chromAberrationMaterial.SetVector("_BlurDistance", new Vector2(0f - blurDistance, blurDistance));
	chromAberrationMaterial.SetFloat("_Luminance", 1f / Mathf.Max(float.Epsilon, luminanceDependency));
	if (flag)
	{
		renderTexture.wrapMode = TextureWrapMode.Clamp;
	}
	else
	{
		source.wrapMode = TextureWrapMode.Clamp;
	}
	Graphics.Blit((!flag) ? source : renderTexture, destination, chromAberrationMaterial, (mode != AberrationMode.Advanced) ? 1 : 2);
	RenderTexture.ReleaseTemporary(renderTexture);
	RenderTexture.ReleaseTemporary(renderTexture2);
}

	public override void Main()
	{
	}

	public Vignetting.AberrationMode mode;

	public float intensity;

	public float chromaticAberration;

	public float axialAberration;

	public float blur;

	public float blurSpread;

	public float luminanceDependency;

	public float blurDistance;

	public Shader vignetteShader;

	private Material vignetteMaterial;

	public Shader separableBlurShader;

	private Material separableBlurMaterial;

	public Shader chromAberrationShader;

	private Material chromAberrationMaterial;

	[Serializable]
	public enum AberrationMode
	{
		Simple,
		Advanced
	}
}
