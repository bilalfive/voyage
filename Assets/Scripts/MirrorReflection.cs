using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class MirrorReflection : MonoBehaviour
{
	public void Awake()
	{
		this.m_TextureSize = ObscuredPrefs.GetInt("mirrorquality", 128);
		this.m_ReflectionTexture = new RenderTexture(this.m_TextureSize, this.m_TextureSize, 16);
		this.m_ReflectionTexture.name = "__MirrorReflection" + base.GetInstanceID();
		this.m_ReflectionTexture.isPowerOfTwo = true;
		this.m_ReflectionTexture.hideFlags = HideFlags.DontSave;
		base.gameObject.GetComponent<Camera>().targetTexture = this.m_ReflectionTexture;
		this.MirrorMaterial.SetTexture("_MainTex", this.m_ReflectionTexture);
	}

	public bool m_DisablePixelLights = true;

	public bool m_DisableTreesAndDetails = true;

	public int m_TextureSize = 128;

	public float m_ClipPlaneOffset = 0.07f;

	private RenderTexture m_ReflectionTexture;

	private static bool s_InsideRendering;

	public Material MirrorMaterial;

	private int c;
}
