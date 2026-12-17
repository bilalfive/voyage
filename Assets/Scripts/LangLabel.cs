using System;
using UnityEngine;
using UnityEngine.UI;

public class LangLabel : MonoBehaviour
{
	private void Start()
	{
		this.UpdateText();
	}

	private void SetText(string newText)
	{
		if (this.useNgui)
		{
			UILabel uilabel = (UILabel)base.gameObject.GetComponent(typeof(UILabel));
			uilabel.text = newText;
		}
		else if (this.useNewGui)
		{
			Text component = base.gameObject.GetComponent<Text>();
			component.text = newText;
		}
		else
		{
			TextMesh textMesh = (TextMesh)base.gameObject.GetComponent(typeof(TextMesh));
			textMesh.text = newText;
		}
	}

	public void UpdateText()
	{
		this.lang = PlayerPrefs.GetString("Lang", "EN");
		if (this.lang == "EN")
		{
			this.SetText(this.EN);
		}
		if (this.lang == "RU")
		{
			this.SetText(this.RU);
		}
	}

	public string RU;

	public string EN;

	private string lang;

	public bool useNgui;

	public bool useNewGui;
}
