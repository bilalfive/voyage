using System;
using System.Globalization;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class BodyColors : MonoBehaviour
{
	private void Start()
	{
		this.l = GameObject.Find("Light").GetComponent<Light>();
	}

	private void Awake()
	{
		this.SimpleMaterial = (Material)Resources.Load("Materials/Body/dummy_simple", typeof(Material));
		this.SpecularMaterial = (Material)Resources.Load("Materials/Body/dummy_specular", typeof(Material));
		this.MetallicMaterial = (Material)Resources.Load("Materials/Body/dummy_metallic", typeof(Material));
		this.ColorShiftMaterial = (Material)Resources.Load("Materials/Body/dummy_shift", typeof(Material));
		this.FlakeMaterial = (Material)Resources.Load("Materials/Body/dummy_sparkle", typeof(Material));
		string defaultValue = "Simple";
		if (this.DefaultSpecular)
		{
			defaultValue = "Specular1";
		}
		if (this.DefaultMetallic)
		{
			defaultValue = "Candy1";
		}
		if (this.DefaultColorShift)
		{
			defaultValue = "ShiftPaint1";
		}
		string @string = ObscuredPrefs.GetString(this.carname + "_material", defaultValue);
		this.SetMaterialFromFile(@string);
		string string2 = ObscuredPrefs.GetString(this.carname + "_bodycolor", "empty");
		if (string2 != "empty")
		{
			this.color = this.HexToColor(string2);
		}
		else
		{
			this.color = this.defaultColor;
		}
		string2 = ObscuredPrefs.GetString(this.carname + "_speccolor", "empty");
		if (string2 != "empty")
		{
			this.SpecularColor = this.HexToColor(string2);
		}
		string2 = ObscuredPrefs.GetString(this.carname + "_reflectcolor", "empty");
		if (string2 != "empty")
		{
			this.ReflectColor = this.HexToColor(string2);
		}
		string2 = ObscuredPrefs.GetString(this.carname + "_highlight", "empty");
		if (string2 != "empty")
		{
			this.Highlight = this.HexToColor(string2);
		}
		string2 = ObscuredPrefs.GetString(this.carname + "_highlight2", "empty");
		if (string2 != "empty")
		{
			this.Highlight2 = this.HexToColor(string2);
		}
		string2 = ObscuredPrefs.GetString(this.carname + "_highlight3", "empty");
		if (string2 != "empty")
		{
			this.Highlight3 = this.HexToColor(string2);
		}
		this.SetUpCubemap();
		this.UpdateCarColor();
		foreach (Renderer renderer in this.bodyRenderer)
		{
			renderer.material = this.bodyMaterials[0];
		}
	}

	public void SaveCarColor()
	{
		ObscuredPrefs.SetString(this.carname + "_material", this.matFile);
		ObscuredPrefs.SetString(this.carname + "_bodycolor", this.ColorToHex(this.color));
		ObscuredPrefs.SetString(this.carname + "_speccolor", this.ColorToHex(this.SpecularColor));
		ObscuredPrefs.SetString(this.carname + "_reflectcolor", this.ColorToHex(this.ReflectColor));
		ObscuredPrefs.SetString(this.carname + "_highlight", this.ColorToHex(this.Highlight));
		ObscuredPrefs.SetString(this.carname + "_highlight2", this.ColorToHex(this.Highlight2));
		ObscuredPrefs.SetString(this.carname + "_highlight3", this.ColorToHex(this.Highlight3));
	}

	public string GetCarColor()
	{
		return this.ColorToHex(this.color);
	}

	public void UpdateCarColor()
	{
		foreach (Material material in this.bodyMaterials)
		{
			material.SetColor("_Color", this.color);
		}
		this.SetSpecialMaterialToParts();
	}

	public void UpdateCarColorAmbient()
	{
		this.calculated_ReflectColor = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.ReflectColor.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.ReflectColor.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.ReflectColor.b);
		switch (this.ColorMode)
		{
		case BodyColors.ColorType.ctSimple:
			this.bodyMaterials[0].SetColor("_ReflectColor", this.calculated_ReflectColor);
			break;
		case BodyColors.ColorType.ctSpecular:
			this.calculated_Color = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.color.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.color.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.color.b);
			this.calculated_Specular = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.SpecularColor.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.SpecularColor.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.SpecularColor.b);
			this.bodyMaterials[0].SetColor("_SpecColor", this.calculated_Specular);
			this.bodyMaterials[0].SetColor("_ReflectColor", this.calculated_ReflectColor);
			break;
		case BodyColors.ColorType.ctMetallic:
			this.calculated_Color = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.color.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.color.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.color.b);
			this.calculated_Highlight = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.Highlight.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.Highlight.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.Highlight.b);
			this.calculated_Specular = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.SpecularColor.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.SpecularColor.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.SpecularColor.b);
			this.bodyMaterials[0].SetColor("_Color", this.calculated_Color);
			this.bodyMaterials[0].SetColor("_HighlightColor", this.calculated_Highlight);
			this.bodyMaterials[0].SetColor("_SpecColor", this.calculated_Specular);
			this.bodyMaterials[0].SetColor("_ReflectColor", this.calculated_ReflectColor);
			break;
		case BodyColors.ColorType.ctColorShift:
			this.calculated_Color = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.color.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.color.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.color.b);
			this.calculated_Highlight = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.Highlight.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.Highlight.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.Highlight.b);
			this.calculated_Highlight2 = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.Highlight2.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.Highlight2.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.Highlight2.b);
			this.calculated_Highlight3 = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.Highlight3.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.Highlight3.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.Highlight3.b);
			this.calculated_Specular = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.SpecularColor.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.SpecularColor.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.SpecularColor.b);
			this.bodyMaterials[0].SetColor("_Color", this.calculated_Color);
			this.bodyMaterials[0].SetColor("_HighlightColor", this.calculated_Highlight);
			this.bodyMaterials[0].SetColor("_HighlightColor2", this.calculated_Highlight2);
			this.bodyMaterials[0].SetColor("_HighlightColor3", this.calculated_Highlight3);
			this.bodyMaterials[0].SetColor("_SpecColor", this.calculated_Specular);
			this.bodyMaterials[0].SetColor("_ReflectColor", this.calculated_ReflectColor);
			break;
		case BodyColors.ColorType.ctSparkle:
			this.calculated_Color = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.color.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.color.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.color.b);
			this.calculated_Specular = new Color((this.l.color.r / 2f + RenderSettings.ambientLight.r / 2f) * this.SpecularColor.r, (this.l.color.g / 2f + RenderSettings.ambientLight.g / 2f) * this.SpecularColor.g, (this.l.color.b / 2f + RenderSettings.ambientLight.b / 2f) * this.SpecularColor.b);
			this.bodyMaterials[0].SetColor("_Color", this.calculated_Color);
			this.bodyMaterials[0].SetColor("_SpecColor", this.calculated_Specular);
			this.bodyMaterials[0].SetColor("_ReflectColor", this.calculated_ReflectColor);
			break;
		}
		foreach (Renderer renderer in this.bodyRenderer)
		{
			renderer.materials[0].CopyPropertiesFromMaterial(this.bodyMaterials[0]);
		}
	}

	private string ColorToHex(Color32 color)
	{
		return color.r.ToString("X2") + color.g.ToString("X2") + color.b.ToString("X2");
	}

	private Color HexToColor(string hex)
	{
		byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
		byte g = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
		byte b = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
		return new Color32(r, g, b, byte.MaxValue);
	}

	private void Update()
	{
		this.UpdateCarColorAmbient();
	}

	public void SetMaterialFromFile(string materialFile)
	{
		Material material = (Material)Resources.Load("Materials/Body/" + materialFile, typeof(Material));
		this.ColorMode = BodyColors.ColorType.ctSimple;
		if (materialFile.Contains("Metallic") || materialFile.Contains("Candy"))
		{
			this.ColorMode = BodyColors.ColorType.ctMetallic;
		}
		if (materialFile.Contains("Gold") || materialFile.Contains("Silver"))
		{
			this.ColorMode = BodyColors.ColorType.ctMetallic;
		}
		if (materialFile.Contains("Shift"))
		{
			this.ColorMode = BodyColors.ColorType.ctColorShift;
		}
		if (materialFile.Contains("Specular"))
		{
			this.ColorMode = BodyColors.ColorType.ctSpecular;
		}
		if (materialFile.Contains("Sparkle"))
		{
			this.ColorMode = BodyColors.ColorType.ctSparkle;
		}
		this.matFile = materialFile;
		if (!material)
		{
			UnityEngine.Debug.Log("Material not set");
		}
		Color reflectColor = material.GetColor("_ReflectColor");
		Color color = material.GetColor("_Color");
		this.color = color;
		this.ReflectColor = reflectColor;
		switch (this.ColorMode)
		{
		case BodyColors.ColorType.ctSimple:
			this.bodyMaterials[0] = this.SimpleMaterial;
			this.bodyMaterials[0].SetColor("_Color", color);
			this.bodyMaterials[0].SetColor("_ReflectColor", reflectColor);
			foreach (Renderer renderer in this.bodyRenderer)
			{
				renderer.materials[0].shader = this.bodyMaterials[0].shader;
				renderer.materials[0].CopyPropertiesFromMaterial(this.bodyMaterials[0]);
			}
			break;
		case BodyColors.ColorType.ctSpecular:
		{
			Color specularColor = material.GetColor("_SpecColor");
			this.bodyMaterials[0] = this.SpecularMaterial;
			this.SpecularColor = specularColor;
			this.bodyMaterials[0].SetColor("_Color", color);
			this.bodyMaterials[0].SetColor("_ReflectColor", reflectColor);
			this.bodyMaterials[0].SetColor("_SpecColor", specularColor);
			foreach (Renderer renderer2 in this.bodyRenderer)
			{
				renderer2.materials[0].shader = this.bodyMaterials[0].shader;
				renderer2.materials[0].CopyPropertiesFromMaterial(this.bodyMaterials[0]);
				renderer2.materials[0].SetColor("_Color", color);
				renderer2.materials[0].SetColor("_ReflectColor", reflectColor);
				renderer2.materials[0].SetColor("_SpecColor", specularColor);
			}
			break;
		}
		case BodyColors.ColorType.ctMetallic:
		{
			Color specularColor = material.GetColor("_SpecColor");
			Color highlight = material.GetColor("_HighlightColor");
			this.SpecularColor = specularColor;
			this.Highlight = highlight;
			this.bodyMaterials[0] = this.MetallicMaterial;
			this.bodyMaterials[0].SetColor("_Color", color);
			this.bodyMaterials[0].SetColor("_ReflectColor", reflectColor);
			this.bodyMaterials[0].SetColor("_SpecColor", specularColor);
			this.bodyMaterials[0].SetColor("_HighlightColor", highlight);
			this.bodyMaterials[0].SetColor("_ReflectColor", reflectColor);
			foreach (Renderer renderer3 in this.bodyRenderer)
			{
				renderer3.materials[0].shader = this.bodyMaterials[0].shader;
				renderer3.materials[0].CopyPropertiesFromMaterial(this.bodyMaterials[0]);
				renderer3.materials[0].SetColor("_Color", color);
				renderer3.materials[0].SetColor("_ReflectColor", reflectColor);
				renderer3.materials[0].SetColor("_SpecColor", specularColor);
				renderer3.materials[0].SetColor("_HighlightColor", highlight);
				renderer3.materials[0].SetColor("_ReflectColor", reflectColor);
			}
			break;
		}
		case BodyColors.ColorType.ctColorShift:
		{
			Color specularColor = material.GetColor("_Color");
			Color highlight = material.GetColor("_HighlightColor");
			Color highlight2 = material.GetColor("_HighlightColor2");
			Color highlight3 = material.GetColor("_HighlightColor3");
			this.SpecularColor = specularColor;
			this.Highlight = highlight;
			this.Highlight2 = highlight2;
			this.Highlight3 = highlight3;
			this.bodyMaterials[0] = this.ColorShiftMaterial;
			this.bodyMaterials[0].SetColor("_Color", color);
			this.bodyMaterials[0].SetColor("_ReflectColor", reflectColor);
			this.bodyMaterials[0].SetColor("_SpecColor", specularColor);
			this.bodyMaterials[0].SetColor("_HighlightColor", highlight);
			this.bodyMaterials[0].SetColor("_HighlightColor2", highlight2);
			this.bodyMaterials[0].SetColor("_HighlightColor3", highlight3);
			foreach (Renderer renderer4 in this.bodyRenderer)
			{
				renderer4.materials[0].shader = this.bodyMaterials[0].shader;
				renderer4.materials[0].CopyPropertiesFromMaterial(this.bodyMaterials[0]);
				renderer4.materials[0].SetColor("_Color", color);
				renderer4.materials[0].SetColor("_ReflectColor", reflectColor);
				renderer4.materials[0].SetColor("_SpecColor", specularColor);
				renderer4.materials[0].SetColor("_HighlightColor", highlight);
				renderer4.materials[0].SetColor("_HighlightColor2", highlight2);
				renderer4.materials[0].SetColor("_HighlightColor3", highlight3);
			}
			break;
		}
		case BodyColors.ColorType.ctSparkle:
		{
			Color specularColor = material.GetColor("_SpecColor");
			this.bodyMaterials[0] = this.FlakeMaterial;
			this.SpecularColor = specularColor;
			float @float = material.GetFloat("_Gloss");
			float float2 = material.GetFloat("_Shininess");
			float float3 = material.GetFloat("_Reflection");
			float float4 = material.GetFloat("_FrezPow");
			float float5 = material.GetFloat("_FrezFalloff");
			float float6 = material.GetFloat("_FlakeScale");
			float float7 = material.GetFloat("_FlakePower");
			float float8 = material.GetFloat("_OuterFlakePower");
			this.bodyMaterials[0].SetColor("_Color", color);
			this.bodyMaterials[0].SetColor("_ReflectColor", reflectColor);
			this.bodyMaterials[0].SetColor("_SpecColor", specularColor);
			this.bodyMaterials[0].SetFloat("_Gloss", @float);
			this.bodyMaterials[0].SetFloat("_Shininess", float2);
			this.bodyMaterials[0].SetFloat("_Reflection", float3);
			this.bodyMaterials[0].SetFloat("_FrezPow", float4);
			this.bodyMaterials[0].SetFloat("_FrezFalloff", float5);
			this.bodyMaterials[0].SetFloat("_FlakeScale", float6);
			this.bodyMaterials[0].SetFloat("_FlakePower", float7);
			this.bodyMaterials[0].SetFloat("_OuterFlakePower", float8);
			foreach (Renderer renderer5 in this.bodyRenderer)
			{
				renderer5.materials[0].shader = this.bodyMaterials[0].shader;
				renderer5.materials[0].CopyPropertiesFromMaterial(this.bodyMaterials[0]);
				renderer5.materials[0].SetColor("_Color", color);
				renderer5.materials[0].SetColor("_ReflectColor", reflectColor);
				renderer5.materials[0].SetColor("_SpecColor", specularColor);
				renderer5.materials[0].SetFloat("_Gloss", @float);
				renderer5.materials[0].SetFloat("_Shininess", float2);
				renderer5.materials[0].SetFloat("_Reflection", float3);
				renderer5.materials[0].SetFloat("_FrezPow", float4);
				renderer5.materials[0].SetFloat("_FrezFalloff", float5);
				renderer5.materials[0].SetFloat("_FlakeScale", float6);
				renderer5.materials[0].SetFloat("_FlakePower", float7);
				renderer5.materials[0].SetFloat("_OuterFlakePower", float8);
			}
			break;
		}
		}
	}

	public Color GetShaderParameter()
	{
		garage garage = (garage)GameObject.Find("garage").GetComponent(typeof(garage));
		if (garage.ShaderParameter == "_Color")
		{
			return this.color;
		}
		if (garage.ShaderParameter == "_ReflectColor")
		{
			return this.ReflectColor;
		}
		if (garage.ShaderParameter == "_SpecColor")
		{
			return this.SpecularColor;
		}
		if (garage.ShaderParameter == "_HighlightColor")
		{
			return this.Highlight;
		}
		if (garage.ShaderParameter == "_HighlightColor2")
		{
			return this.Highlight2;
		}
		if (garage.ShaderParameter == "_HighlightColor3")
		{
			return this.Highlight3;
		}
		return this.color;
	}

	public void SetShaderParameter(Color _color)
	{
		garage garage = (garage)GameObject.Find("garage").GetComponent(typeof(garage));
		UnityEngine.Debug.Log("SetShaderParameter:" + garage.ShaderParameter);
		if (garage.ShaderParameter == "_Color")
		{
			this.color = _color;
		}
		if (garage.ShaderParameter == "_ReflectColor")
		{
			this.ReflectColor = _color;
		}
		if (garage.ShaderParameter == "_SpecColor")
		{
			this.SpecularColor = _color;
		}
		if (garage.ShaderParameter == "_HighlightColor")
		{
			this.Highlight = _color;
		}
		if (garage.ShaderParameter == "_HighlightColor2")
		{
			this.Highlight2 = _color;
		}
		if (garage.ShaderParameter == "_HighlightColor3")
		{
			this.Highlight3 = _color;
		}
		foreach (Renderer renderer in this.bodyRenderer)
		{
			renderer.materials[0].SetColor(garage.ShaderParameter, _color);
		}
	}

	private void SetUpCubemap()
	{
		Cubemap texture = (Cubemap)Resources.Load("Cubemaps/" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
		foreach (Material material in this.bodyMaterials)
		{
			material.SetTexture("_Cube", texture);
		}
	}

	private void SetSpecialMaterialToParts()
	{
		HSBColor hsbcolor = new HSBColor(this.color);
		foreach (Renderer renderer in this.special_material_parts)
		{
			if (hsbcolor.b > 0.5f)
			{
				renderer.materials[0].shader = this.mat_special_for_bright_body_colors.shader;
				renderer.materials[0].CopyPropertiesFromMaterial(this.mat_special_for_bright_body_colors);
			}
			else
			{
				renderer.materials[0].shader = this.mat_special_for_dark_body_colors.shader;
				renderer.materials[0].CopyPropertiesFromMaterial(this.mat_special_for_dark_body_colors);
			}
		}
	}

	public Material[] bodyMaterials;

	public string carname;

	public Color defaultColor;

	public Color color;

	public Color SpecularColor;

	public Color ReflectColor;

	public Color Highlight;

	public Color Highlight2;

	public Color Highlight3;

	public bool DefaultSimple;

	public bool DefaultSpecular;

	public bool DefaultMetallic;

	public bool DefaultColorShift;

	public bool DefaultColorFlake;

	public Material SimpleMaterial;

	public Material SpecularMaterial;

	public Material MetallicMaterial;

	public Material ColorShiftMaterial;

	public Material FlakeMaterial;

	private Color c;

	private Color calculated_Color;

	private Color calculated_Specular;

	private Color calculated_Highlight;

	private Color calculated_Highlight2;

	private Color calculated_Highlight3;

	private Color calculated_ReflectColor;

	public Renderer[] bodyRenderer;

	private Light l;

	public BodyColors.ColorType ColorMode;

	public string matFile;

	public bool AvoidDummyMaterials;

	public Material mat_special_for_dark_body_colors;

	public Material mat_special_for_bright_body_colors;

	public Renderer[] special_material_parts;

	public enum ColorType
	{
		ctSimple,
		ctSpecular,
		ctMetallic,
		ctColorShift,
		ctSparkle
	}
}
