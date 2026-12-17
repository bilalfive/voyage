using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

[Serializable]
public class DecalDescription
{
	public void CheckDefaultData()
	{
		this.UpdateRecordString("full_caption", this.full_caption);
		this.UpdateRecordFloat("XPos", this.Xpos);
		this.UpdateRecordFloat("YPos", this.Ypos);
		this.UpdateRecordFloat("XScale", this.Xscale);
		this.UpdateRecordFloat("YScale", this.Yscale);
		this.UpdateRecordColor("HighlightColor1", this.clrHighlight1);
		this.UpdateRecordColor("HighlightColor2", this.clrHighlight2);
		this.UpdateRecordString("texture", this.texture);
	}

	private void UpdateRecordFloat(string record, float value)
	{
		if (!ObscuredPrefs.HasKey(this.full_caption + "_" + record))
		{
			ObscuredPrefs.SetFloat(this.full_caption + "_" + record, value);
		}
	}

	private void UpdateRecordString(string record, string value)
	{
		if (!ObscuredPrefs.HasKey(this.full_caption + "_" + record))
		{
			ObscuredPrefs.SetString(this.full_caption + "_" + record, value);
		}
	}

	private void UpdateRecordColor(string record, Color value)
	{
		if (!ObscuredPrefs.HasKey(this.full_caption + "_" + record))
		{
			ObscuredPrefs.SetColor(this.full_caption + "_" + record, value);
		}
	}

	public string full_caption;

	public float Xpos;

	public float Ypos;

	public float Xscale = 1f;

	public float Yscale = 1f;

	public Color clrHighlight1;

	public Color clrHighlight2;

	public string texture;
}
