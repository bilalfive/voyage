using System;
using UnityEngine;

public class UIMessages : MonoBehaviour
{
	public void ShowMessage(string header, string text)
	{
		this.message.SetActive(true);
		this.msgHeader.text = header;
		this.msgText.text = text;
	}

	public void HideMessage()
	{
		this.message.SetActive(false);
	}

	public GameObject message;

	public UISprite msgSprite;

	public UILabel msgHeader;

	public UILabel msgText;
}
