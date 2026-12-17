using System;
using UnityEngine;

public class UpgradeButtons : MonoBehaviour
{
	public void SetupUpgradeButtons()
	{
		int num = 0;
		Highway highway = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		foreach (string upgrade_caption in highway.upgrades)
		{
			UpgradeButton upgradeButton = (UpgradeButton)this.bu[num].gameObject.GetComponent(typeof(UpgradeButton));
			upgradeButton.upgrade_caption = upgrade_caption;
			upgradeButton.Init();
			num++;
		}
	}

	public void ShowHideUpgrades(bool bShow)
	{
		base.gameObject.transform.Find("UpgradesPanelIN").gameObject.SetActive(bShow);
	}

	public Transform[] bu;
}
