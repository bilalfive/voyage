using System;
using UnityEngine;

public class ButtonHideObject : MonoBehaviour
{
	private void OnClick()
	{
		if (this.HideObject)
		{
			this.HideObject.SetActive(false);
		}
		else
		{
			base.transform.root.gameObject.SetActive(false);
		}
	}

	public GameObject HideObject;
}
