using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class CarDecals : MonoBehaviour
{
	public void SetDecalParamsFromDB(string decal)
	{
		this.decalName = decal;
		if (this.decal_top)
		{
			this.SetFloat(this.decal_top.materials[0], "top", "XPos");
			this.SetFloat(this.decal_top.materials[0], "top", "YPos");
			this.SetFloat(this.decal_top.materials[0], "top", "XScale");
			this.SetFloat(this.decal_top.materials[0], "top", "YScale");
			this.SetColor(this.decal_top.materials[0], "top", "HighlightColor1", Color.white);
			this.SetColor(this.decal_top.materials[0], "top", "HighlightColor2", Color.black);
			this.SetRendererTexture(this.decal_top, "top", "texture");
		}
		if (this.decal_top_inside)
		{
			this.SetFloat(this.decal_top_inside.materials[0], "top", "XPos");
			this.SetFloat(this.decal_top_inside.materials[0], "top", "YPos");
			this.SetFloat(this.decal_top_inside.materials[0], "top", "XScale");
			this.SetFloat(this.decal_top_inside.materials[0], "top", "YScale");
			this.SetColor(this.decal_top_inside.materials[0], "top", "HighlightColor1", Color.white);
			this.SetColor(this.decal_top_inside.materials[0], "top", "HighlightColor2", Color.black);
			this.SetRendererTexture(this.decal_top_inside, "top", "texture");
		}
		if (this.decal_sides)
		{
			this.SetFloat(this.decal_sides.materials[0], "sides", "XPos");
			this.SetFloat(this.decal_sides.materials[0], "sides", "YPos");
			this.SetFloat(this.decal_sides.materials[0], "sides", "XScale");
			this.SetFloat(this.decal_sides.materials[0], "sides", "YScale");
			this.SetColor(this.decal_sides.materials[0], "sides", "HighlightColor1", Color.white);
			this.SetColor(this.decal_sides.materials[0], "sides", "HighlightColor2", Color.black);
			this.SetRendererTexture(this.decal_sides, "sides", "texture");
		}
		if (this.decal_front)
		{
			this.SetFloat(this.decal_front.materials[0], "front", "XPos");
			this.SetFloat(this.decal_front.materials[0], "front", "YPos");
			this.SetFloat(this.decal_front.materials[0], "front", "XScale");
			this.SetFloat(this.decal_front.materials[0], "front", "YScale");
			this.SetColor(this.decal_front.materials[0], "front", "HighlightColor1", Color.white);
			this.SetColor(this.decal_front.materials[0], "front", "HighlightColor2", Color.black);
			this.SetRendererTexture(this.decal_front, "front", "texture");
		}
		if (this.decal_back)
		{
			this.SetFloat(this.decal_back.materials[0], "back", "XPos");
			this.SetFloat(this.decal_back.materials[0], "back", "YPos");
			this.SetFloat(this.decal_back.materials[0], "back", "XScale");
			this.SetFloat(this.decal_back.materials[0], "back", "YScale");
			this.SetColor(this.decal_back.materials[0], "back", "HighlightColor1", Color.white);
			this.SetColor(this.decal_back.materials[0], "back", "HighlightColor2", Color.black);
			this.SetRendererTexture(this.decal_back, "back", "texture");
		}
	}

	public void SetDecal(string decal)
	{
		if (this.decal_top)
		{
			this.decal_top.gameObject.SetActive(decal != "off");
		}
		if (this.decal_sides)
		{
			this.decal_sides.gameObject.SetActive(decal != "off");
		}
		if (this.decal_front)
		{
			this.decal_front.gameObject.SetActive(decal != "off");
		}
		if (this.decal_back)
		{
			this.decal_back.gameObject.SetActive(decal != "off");
		}
		if (this.decal_top_inside)
		{
			this.decal_top_inside.gameObject.SetActive(decal != "off");
		}
		ObscuredPrefs.SetString(this.CarName + "_decalname", decal);
		this.decalName = decal;
		if (decal != "off")
		{
			this.SetDecalParamsFromDB(decal);
		}
	}

	private void Awake()
	{
		this.decalName = ObscuredPrefs.GetString(this.CarName + "_decalname", "off");
		this.SetDecal(this.decalName);
	}

	private void SetFloat(Material m, string place, string property)
	{
		float @float = ObscuredPrefs.GetFloat(string.Concat(new string[]
		{
			this.CarName,
			"_",
			place,
			"_",
			this.decalName,
			"_",
			property
		}), 1f);
		m.SetFloat("_" + property, @float);
	}

	private void SetColor(Material m, string place, string property, Color defaultColor)
	{
		Color color = ObscuredPrefs.GetColor(string.Concat(new string[]
		{
			this.CarName,
			"_",
			place,
			"_",
			this.decalName,
			"_",
			property
		}), defaultColor);
		m.SetColor("_" + property, color);
	}

	private void SetRendererTexture(Renderer r, string place, string property)
	{
		string @string = ObscuredPrefs.GetString(string.Concat(new string[]
		{
			this.CarName,
			"_",
			place,
			"_",
			this.decalName,
			"_",
			property
		}));
		r.gameObject.SetActive(@string.Length > 0);
		if (this.decalName == "custom")
		{
			UnityEngine.Debug.Log("CD.PathValue=" + @string);
			r.materials[0].mainTexture = this.LoadImageFromGalery(@string, 1024);
		}
		else if (@string.Contains("_all"))
		{
			r.materials[0].mainTexture = (Resources.Load("Decals/" + @string) as Texture);
		}
		else
		{
			r.materials[0].mainTexture = (Resources.Load("Decals/" + @string + "_" + place) as Texture);
		}
	}

	public float GetFloatProperty(string place, string property)
	{
		return ObscuredPrefs.GetFloat(string.Concat(new string[]
		{
			this.CarName,
			"_",
			place,
			"_",
			this.decalName,
			"_",
			property
		}), 0f);
	}

	public void SaveFloatProperty(string place, string property, float value)
	{
		ObscuredPrefs.SetFloat(string.Concat(new string[]
		{
			this.CarName,
			"_",
			place,
			"_",
			this.decalName,
			"_",
			property
		}), value);
		ObscuredPrefs.Save();
		if (place == "top")
		{
			this.SetFloat(this.decal_top.materials[0], place, property);
		}
		if (place == "front")
		{
			this.SetFloat(this.decal_front.materials[0], place, property);
		}
		if (place == "sides")
		{
			this.SetFloat(this.decal_sides.materials[0], place, property);
		}
		if (place == "back")
		{
			this.SetFloat(this.decal_back.materials[0], place, property);
		}
	}

	public void SaveColorProperty(string place, string property, Color value)
	{
		ObscuredPrefs.SetColor(string.Concat(new string[]
		{
			this.CarName,
			"_",
			place,
			"_",
			this.decalName,
			"_",
			property
		}), value);
		ObscuredPrefs.Save();
		if (place == "top" && this.decal_top)
		{
			this.SetColor(this.decal_top.materials[0], place, property, Color.white);
		}
		if (place == "front" && this.decal_front)
		{
			this.SetColor(this.decal_front.materials[0], place, property, Color.white);
		}
		if (place == "sides" && this.decal_sides)
		{
			this.SetColor(this.decal_sides.materials[0], place, property, Color.white);
		}
		if (place == "back" && this.decal_back)
		{
			this.SetColor(this.decal_back.materials[0], place, property, Color.white);
		}
	}

	public Color GetColor1(string place)
	{
		return ObscuredPrefs.GetColor(string.Concat(new string[]
		{
			this.CarName,
			"_",
			place,
			"_",
			this.decalName,
			"_HighlightColor1"
		}), Color.white);
	}

	public Color GetColor2(string place)
	{
		return ObscuredPrefs.GetColor(string.Concat(new string[]
		{
			this.CarName,
			"_",
			place,
			"_",
			this.decalName,
			"_HighlightColor2"
		}), Color.white);
	}

	public Color GetColor1A1(string place)
	{
		Color color = ObscuredPrefs.GetColor(string.Concat(new string[]
		{
			this.CarName,
			"_",
			place,
			"_",
			this.decalName,
			"_HighlightColor1"
		}), Color.white);
		return new Color(color.r, color.g, color.b, 1f);
	}

	public Color GetColor2A1(string place)
	{
		Color color = ObscuredPrefs.GetColor(string.Concat(new string[]
		{
			this.CarName,
			"_",
			place,
			"_",
			this.decalName,
			"_HighlightColor2"
		}), Color.white);
		return new Color(color.r, color.g, color.b, 1f);
	}

	public void ChangeFloatProperty(string place, string property, float delta)
	{
		float value = this.GetFloatProperty(place, property) + delta;
		this.SaveFloatProperty(place, property, value);
	}

	private Texture LoadImageFromGalery(string path, int maxSize)
	{
		Texture texture = NativeGallery.LoadImageAtPath(path, maxSize, true, true, false);
		if (texture == null)
		{
			UnityEngine.Debug.Log("CD.LoadImageFromGalery.Couldn't load texture from " + path);
			return null;
		}
		return texture;
	}

	public void SaveCustomDecalPath(string place, string path)
	{
		ObscuredPrefs.SetString(this.CarName + "_" + place + "_custom_texture", path);
	}

	private void SetTexture(Material m, string place, string property)
	{
		string @string = ObscuredPrefs.GetString(string.Concat(new string[]
		{
			this.CarName,
			"_",
			place,
			"_",
			this.decalName,
			"_",
			property
		}));
		m.mainTexture = (Resources.Load("Decals/" + @string + "_" + place) as Texture);
	}

	public string CarName;

	public Renderer decal_top;

	public Renderer decal_sides;

	public Renderer decal_front;

	public Renderer decal_back;

	public string decalName;

	public Renderer decal_top_inside;

	public bool showed_decal_top_export;
}
