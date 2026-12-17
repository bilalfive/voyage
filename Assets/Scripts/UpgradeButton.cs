using System;
using UnityEngine;

public class UpgradeButton : MonoBehaviour
{
	public void Init()
	{
		if (!GameObject.Find("Upgradable").transform.Find(this.upgrade_caption))
		{
			this.canInstall = false;
			base.gameObject.SetActive(false);
			return;
		}
		this.u = (Upgrade)GameObject.Find("Upgradable").transform.Find(this.upgrade_caption).GetComponent(typeof(Upgrade));
		foreach (string text in this.u.requireList)
		{
			UnityEngine.Debug.Log(text);
			Upgrade upgrade = (Upgrade)GameObject.Find("Upgradable").transform.Find(text).GetComponent(typeof(Upgrade));
			if (!upgrade.installed)
			{
				this.canInstall = false;
				base.gameObject.SetActive(false);
				return;
			}
		}
		this.lang = PlayerPrefs.GetString("Lang", "RU");
		this.CheckInstalled();
		this.icon.spriteName = this.upgrade_caption;
		UISpriteData atlasSprite = this.icon.GetAtlasSprite();
		float num = (float)atlasSprite.width / (float)atlasSprite.height;
		if (atlasSprite.width > atlasSprite.height)
		{
			this.icon.width = 110;
			this.icon.height = Mathf.RoundToInt(110f / num);
		}
		else
		{
			this.icon.height = 110;
			this.icon.width = Mathf.RoundToInt(110f * num);
		}
	}

	private void OnClick()
	{
		if (this.canInstall)
		{
			if (!this.installed)
			{
				Upgradable upgradable = (Upgradable)GameObject.Find("Upgradable").GetComponent(typeof(Upgradable));
				upgradable.InstallUpgrade(GameObject.Find("Upgradable").transform.Find(this.upgrade_caption).gameObject);
				this.CheckInstalled();
			}
			else
			{
				Upgradable upgradable2 = (Upgradable)GameObject.Find("Upgradable").GetComponent(typeof(Upgradable));
				upgradable2.UnistallUpgrade(GameObject.Find("Upgradable").transform.Find(this.upgrade_caption).gameObject);
				this.CheckInstalled();
			}
			Upgradable upgradable3 = (Upgradable)GameObject.Find("Upgradable").GetComponent(typeof(Upgradable));
			upgradable3.SetDynoStatusNotMeasured();
			this.sndUpgrade.Play();
		}
		else
		{
			this.sndError.Play();
		}
	}

	private void CheckInstalled()
	{
		if (this.canInstall)
		{
			Upgradable upgradable = (Upgradable)GameObject.Find("Upgradable").GetComponent(typeof(Upgradable));
			this.installed = upgradable.IsInstalled(this.upgrade_caption);
			if (this.lang == "EN")
			{
				this.labelCaption.text = this.u.cap_eng;
				if (this.installed)
				{
					this.labelState.text = "installed";
				}
				else
				{
					this.labelState.text = string.Empty;
				}
			}
			if (this.lang == "RU")
			{
				this.labelCaption.text = this.u.cap_rus;
				if (this.installed)
				{
					this.labelState.text = "установлено";
				}
				else
				{
					this.labelState.text = string.Empty;
				}
			}
		}
	}

	public string upgrade_caption;

	public UISprite icon;

	public UILabel labelCaption;

	public UILabel labelState;

	public AudioSource sndUpgrade;

	public AudioSource sndError;

	private string lang;

	private bool installed;

	private bool canInstall = true;

	private Upgrade u;
}
