using System;
using UnityEngine;

public class MenuDemo : MonoBehaviour
{
	private void Start()
	{
		this.inventoryWindow = GameObject.Find("InventoryWindow");
		this.questWindow = GameObject.Find("QuestWindow");
		this.skillWindow = GameObject.Find("SkillWindow");
		this.settingsWindow = GameObject.Find("SettingsWindow");
		this.skillTooltip = GameObject.Find("Tooltip Skill");
		this.skillTooltip.SetActive(false);
		this.itemTooltip = GameObject.Find("Tooltip Item");
		this.itemTooltip.SetActive(false);
		this.genericTooltip = GameObject.Find("Tooltip Generic");
		this.genericTooltip.SetActive(false);
		foreach (UIButton uibutton in base.transform.GetComponentsInChildren<UIButton>())
		{
			UIEventListener uieventListener = UIEventListener.Get(uibutton.gameObject);
			uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnButtonClick));
		}
		foreach (string value in MenuDemo.ToolTipableNames)
		{
			foreach (Transform transform in UnityEngine.Object.FindObjectsOfType(typeof(Transform)))
			{
				if (transform.name.Contains(value))
				{
					UIEventListener uieventListener2 = UIEventListener.Get(transform.gameObject);
					uieventListener2.onHover = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener2.onHover, new UIEventListener.BoolDelegate(this.OnHover));
				}
			}
		}
		this.inventoryWindow.SetActive(false);
		this.questWindow.SetActive(false);
		this.skillWindow.SetActive(false);
		this.settingsWindow.SetActive(false);
	}

	private void OnHover(GameObject target, bool isOver)
	{
		string name = target.name;
		switch (name)
		{
		case "SkillItemDisabled":
		case "SkillItem":
			this.skillTooltip.SetActive(isOver);
			this.SetTooltipPos(target.transform.position, this.skillTooltip);
			break;
		case "ItemHP":
			this.itemTooltip.SetActive(isOver);
			this.SetTooltipPos(target.transform.position, this.itemTooltip);
			break;
		case "Stats":
			this.genericTooltip.SetActive(isOver);
			this.SetTooltipPos(target.transform.position, this.genericTooltip);
			break;
		}
	}

	private void SetTooltipPos(Vector3 targetPos, GameObject tooltipWindow)
	{
		Vector3 position = targetPos;
		Vector3 extents = tooltipWindow.GetComponent<Collider>().bounds.extents;
		if (targetPos.x > 0f)
		{
			position.x -= extents.x + 0.1f;
		}
		else
		{
			position.x += extents.x + 0.1f;
		}
		position.z = -0.1f;
		tooltipWindow.transform.position = position;
	}

	private void OnButtonClick(GameObject target)
	{
		string name = target.name;
		switch (name)
		{
		case "BtnInventory":
			this.inventoryWindow.SetActive(!this.inventoryWindow.activeInHierarchy);
			break;
		case "BtnQuest":
			this.questWindow.SetActive(!this.questWindow.activeInHierarchy);
			break;
		case "BtnSkill":
			this.skillWindow.SetActive(!this.skillWindow.activeInHierarchy);
			break;
		case "BtnSettings":
			this.settingsWindow.SetActive(!this.settingsWindow.activeInHierarchy);
			break;
		case "BtnCloseInventory":
			this.inventoryWindow.SetActive(false);
			break;
		case "BtnCloseQuest":
			this.questWindow.SetActive(false);
			break;
		case "BtnDecline":
			this.questWindow.SetActive(false);
			break;
		case "BtnAccept":
			this.questWindow.SetActive(false);
			break;
		case "BtnCloseSkill":
			this.skillWindow.SetActive(false);
			break;
		case "BtnCloseSettings":
			this.settingsWindow.SetActive(false);
			break;
		case "BtnQuit":
			this.settingsWindow.SetActive(false);
			break;
		}
	}

	private void Update()
	{
	}

	private GameObject inventoryWindow;

	private GameObject questWindow;

	private GameObject skillWindow;

	private GameObject settingsWindow;

	private GameObject skillTooltip;

	private GameObject itemTooltip;

	private GameObject genericTooltip;

	private static string[] ToolTipableNames = new string[]
	{
		"ItemHP",
		"SkillItem",
		"SkillItemDisabled",
		"Stats"
	};
}
