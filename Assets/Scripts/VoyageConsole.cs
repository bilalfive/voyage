using System;
using System.Globalization;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

[RequireComponent(typeof(UIInput))]
public class VoyageConsole : MonoBehaviour
{
	private void Start()
	{
		this.g = (garage)GameObject.Find("garage").GetComponent(typeof(garage));
		this.lang = PlayerPrefs.GetString("Lang", "EN");
		this.mInput = base.GetComponent<UIInput>();
		this.mInput.label.maxLineCount = 1;
		if (this.lang == "EN")
		{
			this.textList.Add("Voyage 4 Console.");
			this.textList.Add("Version 1.32.");
			this.textList.Add("Type \"help\" to get online help.");
			this.textList.Add("Application folder: " + Application.persistentDataPath);
			this.error_len = "[FF0000]Error command processing[-]";
			this.command_ok = "[FF0000]Command executed[-]";
		}
		if (this.lang == "RU")
		{
			this.textList.Add("Русский водила 3 Консоль.");
			this.textList.Add("Версия 1.32.");
			this.textList.Add("Наберите \"help\" для помощи онлайн.");
			this.textList.Add("Папка приложения: " + Application.persistentDataPath);
			this.error_len = "[FF0000]Ошибка обработки команды[-]";
			this.command_ok = "[FF0000]Команда выполнена[-]";
		}
	}

	public void OnSubmit()
	{
		if (this.textList != null)
		{
			string text = NGUIText.StripSymbols(this.mInput.value.Trim());
			if (!string.IsNullOrEmpty(text))
			{
				string text2;
				if (text.Contains(" "))
				{
					text2 = this.setValue(text);
				}
				else
				{
					text2 = this.getValue(text);
				}
				UnityEngine.Debug.Log(text2);
				this.textList.Add(text2);
				this.mInput.value = string.Empty;
				this.mInput.isSelected = false;
			}
		}
	}

	public string setValue(string text)
	{
		int num = text.IndexOf(" ");
		string text2 = string.Empty;
		string text3 = string.Empty;
		int num2 = 0;
		bool flag = true;
		string text4 = string.Empty;
		string str = string.Empty;
		if (num <= 1)
		{
			return this.error_len;
		}
		text2 = text.Substring(0, num);
		text3 = text.Substring(num, text.Length - num);
		if (text2 == "color")
		{
			Color color;
			try
			{
				color = this.HexToColor(text3.Trim());
			}
			catch
			{
				return this.error_len;
			}
			if (this.g.car.GetComponent(typeof(BodyColors)))
			{
				BodyColors bodyColors = (BodyColors)this.g.car.GetComponent(typeof(BodyColors));
				bodyColors.color = color;
				bodyColors.SaveCarColor();
				bodyColors.UpdateCarColor();
				return "color=" + text3;
			}
			if (this.lang == "EN")
			{
				return "This car does not support color settings";
			}
			return "Этой машине нельзя устанавливать цвет";
		}
		if (text2 == "install")
		{
			Upgradable upgradable = (Upgradable)GameObject.Find("Upgradable").GetComponent(typeof(Upgradable));
			upgradable.InstallUpgrade(GameObject.Find("Upgradable").transform.Find(text3.Trim()).gameObject);
		}
		else if (text2 == "uninstall")
		{
			Upgradable upgradable2 = (Upgradable)GameObject.Find("Upgradable").GetComponent(typeof(Upgradable));
			upgradable2.UnistallUpgrade(GameObject.Find("Upgradable").transform.Find(text3.Trim()).gameObject);
		}
		else if (text2 == "loadlevel")
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene(text3.Trim());
		}
		else
		{
			flag = int.TryParse(text3, out num2);
			if (!flag)
			{
				return this.error_len;
			}
		}
		foreach (string text5 in this.vars)
		{
			if (text5.ToUpper() == text2.ToUpper())
			{
				text4 = text5;
			}
		}
		if (text4 == string.Empty)
		{
			flag = false;
		}
		if (!flag)
		{
			return this.error_len;
		}
		if (text4.ToLower() == "quality")
		{
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 > 6)
			{
				num2 = 6;
			}
			if (this.lang == "EN")
			{
				str = "\n[FF0000]Requires a restart of the game[-]";
			}
			else
			{
				str = "\n[FF0000]Требуется перезапуск игры[-]";
			}
		}
		else if (text4.ToLower() == "steerbuttons")
		{
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 > 1)
			{
				num2 = 1;
			}
		}
		else if (text4.ToLower() == "mincutdistance")
		{
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 > 2000)
			{
				num2 = 2000;
			}
		}
		else if (text4.ToLower() == "autodetail")
		{
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 > 1)
			{
				num2 = 1;
			}
		}
		else if (text4.ToLower() == "mirrorquality")
		{
			if (num2 < 32)
			{
				num2 = 16;
			}
			else if (num2 < 64)
			{
				num2 = 32;
			}
			else if (num2 < 128)
			{
				num2 = 64;
			}
			else if (num2 < 256)
			{
				num2 = 128;
			}
			else if (num2 < 512)
			{
				num2 = 256;
			}
			else if (num2 < 1024)
			{
				num2 = 512;
			}
			else
			{
				num2 = 1024;
			}
		}
		else if (text4.ToLower() == "trees")
		{
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 > 2000)
			{
				num2 = 2000;
			}
		}
		else if (text4.ToLower() == "farclip")
		{
			if (num2 < -1)
			{
				num2 = -1;
			}
			if (num2 > 1200)
			{
				num2 = 1200;
			}
		}
		else
		{
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 > 1)
			{
				num2 = 1;
			}
		}
		ObscuredPrefs.SetInt(text2.ToLower(), num2);
		int @int = ObscuredPrefs.GetInt(text2, 0);
		UnityEngine.Debug.Log("State1");
		return text2 + "=" + @int.ToString() + str;
	}

	public string getValue(string text)
	{
		string empty = string.Empty;
		string a = string.Empty;
		if (text == "color")
		{
			if (this.g.car.GetComponent(typeof(BodyColors)))
			{
				BodyColors bodyColors = (BodyColors)this.g.car.GetComponent(typeof(BodyColors));
				string carColor = bodyColors.GetCarColor();
				if (this.lang == "EN")
				{
					return text + " is " + carColor;
				}
				return text + " равно " + carColor;
			}
			else
			{
				if (this.lang == "EN")
				{
					return "This car does not support color settings";
				}
				return "Этой машина не поддерживает изменение цвета";
			}
		}
		else
		{
			foreach (string text2 in this.vars)
			{
				if (text2.ToUpper() == text.ToUpper())
				{
					a = text2;
				}
			}
			int @int = ObscuredPrefs.GetInt(text, 0);
			bool flag = true;
			if (text == "update")
			{
				VoyageSettings voyageSettings = (VoyageSettings)GameObject.Find("VoyageSettings").GetComponent(typeof(VoyageSettings));
				voyageSettings.UpdateSettings();
				return this.command_ok;
			}
			if (text == "restart")
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
			}
			if (text == "exit")
			{
				Application.Quit();
			}
			if (text == "reset")
			{
				ObscuredPrefs.DeleteAll();
				return this.command_ok;
			}
			if (text == "help")
			{
				if (this.lang == "EN")
				{
					Application.OpenURL("http://existage.com/v4consoleen");
				}
				else
				{
					Application.OpenURL("http://existage.com/v4consoleru");
				}
				return this.command_ok;
			}
			if (a == string.Empty)
			{
				flag = false;
			}
			if (!flag)
			{
				return this.error_len;
			}
			if (this.lang == "EN")
			{
				return text + " is " + @int.ToString();
			}
			return text + " равно " + @int.ToString();
		}
	}

	private string ColorToHex(Color32 color)
	{
		return color.r.ToString("X2") + color.g.ToString("X2") + color.b.ToString("X2");
	}

	private Color HexToColor(string hex)
	{
		byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
		byte b = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
		byte b2 = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
		return new Color32(r, b, b2, byte.MaxValue);
	}

	public UITextList textList;

	private UIInput mInput;

	private string lang;

	public string[] vars;

	private string error_len;

	private string command_ok;

	private garage g;
}
