using System;
using UnityEngine;

[ExecuteInEditMode]
public class UpgradeDebug : MonoBehaviour
{
	private void Update()
	{
		if (this.install != this.last_install)
		{
			this.last_install = this.install;
			if (this.last_install)
			{
				Upgradable upgradable = (Upgradable)GameObject.Find("Upgradable").GetComponent(typeof(Upgradable));
				upgradable.InstallUpgrade(this.upgrade);
			}
			else
			{
				Upgradable upgradable2 = (Upgradable)GameObject.Find("Upgradable").GetComponent(typeof(Upgradable));
				upgradable2.UnistallUpgrade(this.upgrade);
			}
		}
	}

	public GameObject upgrade;

	public bool install;

	private bool last_install;
}
