using System;
using System.Collections;
using UnityEngine;

public class Bars : MonoBehaviour
{
	private IEnumerator Start()
	{
		this.uiTexture = base.GetComponent<UITexture>();
		if (this.uiTexture == null || this.uiTexture.material == null)
		{
			UnityEngine.Debug.LogWarning("Could not find UITexture or material");
			base.enabled = false;
			yield break;
		}
		yield return null;
		yield return null;
		this.barMaterial = this.uiTexture.drawCall.dynamicMaterial;
		yield break;
	}

	private void Update()
	{
		if (this.barMaterial == null)
		{
			return;
		}
		if (this.cutOffValue < 0f)
		{
			this.cutOffValue = 0f;
		}
		else if (this.cutOffValue > 1f)
		{
			this.cutOffValue = 1f;
		}
		if (this.lastCutOffValue != this.cutOffValue)
		{
			this.lastCutOffValue = this.cutOffValue;
			this.barMaterial.SetFloat("_Cutoff", this.cutOffValue);
		}
	}

	private float lastCutOffValue;

	public float cutOffValue;

	private UITexture uiTexture;

	private Material barMaterial;
}
