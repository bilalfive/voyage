using System;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Motion Blur Edge")]
public class MotionBlurEdge : global::ImageEffectBase
{
	protected new void OnDisable()
	{
		base.OnDisable();
		UnityEngine.Object.DestroyImmediate(this.accumTexture);
	}

	private void Awake()
	{
		this.myTransform = base.transform;
	}

	private void FixedUpdate()
	{
		if (this.maxSpeed < 0f)
		{
			this.maxSpeed = 0f;
		}
		this.minSpeed = Mathf.Clamp(this.minSpeed, 0f, this.maxSpeed);
		this.speed = Mathf.Abs(Vector3.Dot(this.myTransform.forward, this.myTransform.position - this.lastPos)) / Time.deltaTime;
		this.lastPos = this.myTransform.position;
		this.speedFactor = Mathf.Clamp01(Mathf.InverseLerp(this.minSpeed, this.maxSpeed, this.speed));
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.accumTexture == null || this.accumTexture.width != source.width || this.accumTexture.height != source.height)
		{
			if (this.accumTexture != null)
			{
				UnityEngine.Object.DestroyImmediate(this.accumTexture);
			}
			this.accumTexture = new RenderTexture(source.width, source.height, 0);
			this.accumTexture.hideFlags = HideFlags.HideAndDontSave;
			global::ImageEffects.Blit(source, this.accumTexture);
		}
		if (this.debugView)
		{
			Shader.EnableKeyword("MOTIONBLUREDGE_DEBUG");
			Shader.DisableKeyword("MOTIONBLUREDGE_NORMAL");
		}
		else
		{
			Shader.EnableKeyword("MOTIONBLUREDGE_NORMAL");
			Shader.DisableKeyword("MOTIONBLUREDGE_DEBUG");
		}
		this.endRadius = Mathf.Clamp(this.endRadius, 0.01f, 10f);
		this.startRadius = Mathf.Clamp(this.startRadius, 0.01f, 10f);
		float num = this.endRadius * (float)source.height * 0.5f;
		float num2 = this.startRadius * (float)source.height * 0.5f;
		float num3 = 1f / (num - num2);
		float w = num3 * num2;
		Shader.SetGlobalVector("_WindowsCorrection", new Vector4((float)source.width, (float)source.height, 0f, 0f));
		base.material.SetTexture("_MainTex", this.accumTexture);
		base.material.SetFloat("_AccumOrig", 1f - this.blurAmount * this.speedFactor);
		base.material.SetVector("_CenterPos", new Vector4((float)source.width * (0.5f + this.centerOffsetX), (float)source.height * (0.5f + this.centerOffsetY), num3, w));
		base.material.SetFloat("_TransitionCurve", this.transitionCurve);
		global::ImageEffects.BlitWithMaterial(base.material, source, this.accumTexture);
		global::ImageEffects.Blit(this.accumTexture, destination);
	}

	public float blurAmount = 0.8f;

	public float endRadius = 0.5f;

	public float startRadius = 0.2f;

	public float minSpeed = 10f;

	public float maxSpeed = 60f;

	public float centerOffsetX;

	public float centerOffsetY;

	public float transitionCurve = 1f;

	public bool debugView;

	private float speedFactor;

	private float speed;

	private Vector3 lastPos = Vector3.zero;

	private Transform myTransform;

	private RenderTexture accumTexture;
}
