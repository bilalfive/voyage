using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class JumpSprite : MonoBehaviour
{
	private void Start()
	{
		this.playerPoint = ObscuredPrefs.GetString("PlayerPoint", "P0");
		bool @bool = ObscuredPrefs.GetBool(this.PlayerPoint1, false);
		bool bool2 = ObscuredPrefs.GetBool(this.PlayerPoint2, false);
		bool flag = @bool || bool2;
		base.gameObject.SetActive(flag || this.PlayerPoint1 == "P0");
		if (this.playerPoint == this.PlayerPoint1 || this.playerPoint == this.PlayerPoint2)
		{
			UIButton uibutton = (UIButton)base.gameObject.GetComponent(typeof(UIButton));
			uibutton.normalSprite = "MapPointHere";
			uibutton.hoverSprite = "MapPointHere";
			uibutton.pressedSprite = "MapPointHere";
		}
	}

	private void OnClick()
	{
		UILabel uilabel = (UILabel)GameObject.Find("LoadingSprite").GetComponent(typeof(UILabel));
		uilabel.color = new Color(0f, 0f, 0f, 1f);
		ObscuredPrefs.SetString("PlayerPoint", this.PlayerPoint2);
		ObscuredPrefs.SetBool(this.PlayerPoint2, true);
		FaderNGUI faderNGUI = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
		faderNGUI.FadeOut(this.WayFromPoint(this.PlayerPoint2));
	}

	private string WayFromPoint(string point)
	{
		if (point == "P0" || point == "P1")
		{
			return "way1";
		}
		if (point == "P2" || point == "P3" || point == "P32")
		{
			return "way2";
		}
		if (point == "P4" || point == "P5")
		{
			return "way3";
		}
		if (point == "P6" || point == "P7")
		{
			return "way4";
		}
		if (point == "P8" || point == "P9" || point == "10" || point == "P25")
		{
			return "way5";
		}
		if (point == "P11" || point == "P12")
		{
			return "way6";
		}
		if (point == "P13" || point == "P14")
		{
			return "way7";
		}
		if (point == "P15" || point == "P16")
		{
			return "way8";
		}
		if (point == "P17" || point == "P18")
		{
			return "way9";
		}
		if (point == "P19" || point == "P20" || point == "P20N")
		{
			return "way10";
		}
		if (point == "P21" || point == "P22" || point == "P34")
		{
			return "way11";
		}
		if (point == "P23" || point == "P24")
		{
			return "way13";
		}
		if (point == "P26" || point == "P27")
		{
			return "way14";
		}
		if (point == "P28" || point == "P30" || point == "P31")
		{
			return "way15";
		}
		if (point == "P29" || point == "P33")
		{
			return "way16";
		}
		if (point == "P36" || point == "P35")
		{
			return "way17";
		}
		return "way1";
	}

	public string PlayerPoint1;

	public string PlayerPoint2;

	private string playerPoint;
}
