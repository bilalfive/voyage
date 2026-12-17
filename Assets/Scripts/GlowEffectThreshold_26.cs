using System;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/GlowThreshold_26")]
[ExecuteInEditMode]
public class GlowEffectThreshold_26 : MonoBehaviour
{
	protected static Material compositeMaterial
	{
		get
		{
			if (GlowEffectThreshold_26.m_CompositeMaterial == null)
			{
				GlowEffectThreshold_26.m_CompositeMaterial = new Material(GlowEffectThreshold_26.compositeMatString);
				GlowEffectThreshold_26.m_CompositeMaterial.hideFlags = HideFlags.HideAndDontSave;
				GlowEffectThreshold_26.m_CompositeMaterial.shader.hideFlags = HideFlags.HideAndDontSave;
			}
			return GlowEffectThreshold_26.m_CompositeMaterial;
		}
	}

	protected static Material blurMaterial
	{
		get
		{
			if (GlowEffectThreshold_26.m_BlurMaterial == null)
			{
				GlowEffectThreshold_26.m_BlurMaterial = new Material(GlowEffectThreshold_26.blurMatString);
				GlowEffectThreshold_26.m_BlurMaterial.hideFlags = HideFlags.HideAndDontSave;
				GlowEffectThreshold_26.m_BlurMaterial.shader.hideFlags = HideFlags.HideAndDontSave;
			}
			return GlowEffectThreshold_26.m_BlurMaterial;
		}
	}

	protected Material downsampleMaterial
	{
		get
		{
			if (this.m_DownsampleMaterial == null)
			{
				this.m_DownsampleMaterial = new Material(this.downsampleShader);
				this.m_DownsampleMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_DownsampleMaterial;
		}
	}

	protected void OnDisable()
	{
		if (GlowEffectThreshold_26.m_CompositeMaterial)
		{
			UnityEngine.Object.DestroyImmediate(GlowEffectThreshold_26.m_CompositeMaterial.shader);
			UnityEngine.Object.DestroyImmediate(GlowEffectThreshold_26.m_CompositeMaterial);
		}
		if (GlowEffectThreshold_26.m_BlurMaterial)
		{
			UnityEngine.Object.DestroyImmediate(GlowEffectThreshold_26.m_BlurMaterial.shader);
			UnityEngine.Object.DestroyImmediate(GlowEffectThreshold_26.m_BlurMaterial);
		}
		if (this.m_DownsampleMaterial)
		{
			UnityEngine.Object.DestroyImmediate(this.m_DownsampleMaterial);
		}
	}

	protected void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.downsampleShader == null)
		{
			UnityEngine.Debug.Log("No downsample shader assigned! Disabling glow.");
			base.enabled = false;
		}
		else
		{
			if (!GlowEffectThreshold_26.blurMaterial.shader.isSupported)
			{
				base.enabled = false;
			}
			if (!GlowEffectThreshold_26.compositeMaterial.shader.isSupported)
			{
				base.enabled = false;
			}
			if (!this.downsampleMaterial.shader.isSupported)
			{
				base.enabled = false;
			}
		}
	}

	public void FourTapCone(RenderTexture source, RenderTexture dest, int iteration)
	{
		float num = 0.5f + (float)iteration * this.blurSpread;
		Graphics.BlitMultiTap(source, dest, GlowEffectThreshold_26.blurMaterial, new Vector2[]
		{
			new Vector2(-num, -num),
			new Vector2(-num, num),
			new Vector2(num, num),
			new Vector2(num, -num)
		});
	}

	private void DownSample4x(RenderTexture source, RenderTexture dest)
	{
		this.downsampleMaterial.SetFloat("_GlowThreshold", this.glowThreshold);
		this.downsampleMaterial.color = new Color(this.glowTint.r, this.glowTint.g, this.glowTint.b, this.glowTint.a / 4f);
		Graphics.Blit(source, dest, this.downsampleMaterial);
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.glowThreshold = Mathf.Clamp(this.glowThreshold, 0f, 1f);
		this.glowIntensity = Mathf.Clamp(this.glowIntensity, 0f, 10f);
		this.blurIterations = Mathf.Clamp(this.blurIterations, 0, 30);
		this.blurSpread = Mathf.Clamp(this.blurSpread, 0.5f, 1f);
		RenderTexture temporary = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0);
		RenderTexture temporary2 = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0);
		this.DownSample4x(source, temporary);
		float num = Mathf.Clamp01((this.glowIntensity - 1f) / 4f);
		GlowEffectThreshold_26.blurMaterial.color = new Color(1f, 1f, 1f, 0.25f + num);
		bool flag = true;
		for (int i = 0; i < this.blurIterations; i++)
		{
			if (flag)
			{
				this.FourTapCone(temporary, temporary2, i);
			}
			else
			{
				this.FourTapCone(temporary2, temporary, i);
			}
			flag = !flag;
		}
		global::ImageEffects.Blit(source, destination);
		if (flag)
		{
			this.BlitGlow(temporary, destination);
		}
		else
		{
			this.BlitGlow(temporary2, destination);
		}
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	public void BlitGlow(RenderTexture source, RenderTexture dest)
	{
		GlowEffectThreshold_26.compositeMaterial.color = new Color(1f, 1f, 1f, Mathf.Clamp01(this.glowIntensity));
		Graphics.Blit(source, dest, GlowEffectThreshold_26.compositeMaterial);
	}

	public float glowThreshold = 0.25f;

	public float glowIntensity = 1.5f;

	public int blurIterations = 3;

	public float blurSpread = 0.7f;

	public Color glowTint = new Color(1f, 1f, 1f, 0f);

	private static string compositeMatString = "Shader \"GlowCompose\" {\n\tProperties {\n\t\t_Color (\"Glow Amount\", Color) = (1,1,1,1)\n\t\t_MainTex (\"\", RECT) = \"white\" {}\n\t}\n\tSubShader {\n\t\tPass {\n\t\t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\t\tBlend One One\n\t\t\tSetTexture [_MainTex] {constantColor [_Color] combine constant * texture DOUBLE}\n\t\t}\n\t}\n\tFallback off\n}";

	private static Material m_CompositeMaterial;

	private static string blurMatString = "Shader \"GlowConeTap\" {\n\tProperties {\n\t\t_Color (\"Blur Boost\", Color) = (0,0,0,0.25)\n\t\t_MainTex (\"\", RECT) = \"white\" {}\n\t}\n\tSubShader {\n\t\tPass {\n\t\t\tZTest Always Cull Off ZWrite Off Fog { Mode Off }\n\t\t\tSetTexture [_MainTex] {constantColor [_Color] combine texture * constant alpha}\n\t\t\tSetTexture [_MainTex] {constantColor [_Color] combine texture * constant + previous}\n\t\t\tSetTexture [_MainTex] {constantColor [_Color] combine texture * constant + previous}\n\t\t\tSetTexture [_MainTex] {constantColor [_Color] combine texture * constant + previous}\n\t\t}\n\t}\n\tFallback off\n}";

	private static Material m_BlurMaterial;

	public Shader downsampleShader;

	private Material m_DownsampleMaterial;
}
