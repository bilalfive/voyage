using System;
using UnityEngine;

public class ReflectionMaterials : MonoBehaviour
{
	private void Start()
	{
		this.SetUpCubemap();
	}

	private void Update()
	{
		this.UpdateCarColorAmbient();
	}

	public void UpdateCarColorAmbient()
	{
		foreach (ReflectionMaterial reflectionMaterial in this.materials)
		{
			this.calculated_ReflectColor = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * reflectionMaterial.ReflectionColor.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * reflectionMaterial.ReflectionColor.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * reflectionMaterial.ReflectionColor.b);
			reflectionMaterial.material.SetColor("_ReflectColor", this.calculated_ReflectColor);
		}
	}

	private void SetUpCubemap()
	{
		this.l = GameObject.Find("Light").GetComponent<Light>();
		Cubemap texture = (Cubemap)Resources.Load("Cubemaps/" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
		foreach (ReflectionMaterial reflectionMaterial in this.materials)
		{
			reflectionMaterial.material.SetTexture("_Cube", texture);
		}
	}

	public ReflectionMaterial[] materials;

	private Color calculated_ReflectColor;

	private Light l;
}
