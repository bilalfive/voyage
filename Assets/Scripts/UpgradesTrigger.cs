using System;
using UnityEngine;

public class UpgradesTrigger : MonoBehaviour
{
	private void OnTriggerEnter()
	{
		UpgradeButtons upgradeButtons = (UpgradeButtons)this.UpgradesPanel.GetComponent(typeof(UpgradeButtons));
		upgradeButtons.SetupUpgradeButtons();
		upgradeButtons.ShowHideUpgrades(true);
	}

	private void OnTriggerExit()
	{
		UpgradeButtons upgradeButtons = (UpgradeButtons)this.UpgradesPanel.GetComponent(typeof(UpgradeButtons));
		upgradeButtons.SetupUpgradeButtons();
		upgradeButtons.ShowHideUpgrades(false);
	}

	public GameObject UpgradesPanel;
}
