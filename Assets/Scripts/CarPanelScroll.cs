using System;
using UnityEngine;

public class CarPanelScroll : MonoBehaviour
{
	private void OnClick()
	{
		UnityEngine.Debug.Log("click");
		float num = this.CarPanel.transform.localPosition.x;
		num += this.deltaX;
		if (num < this.minX)
		{
			num = this.minX;
		}
		if (num > this.maxX)
		{
			num = this.maxX;
		}
		this.CarPanel.transform.localPosition = new Vector3(num, this.CarPanel.transform.position.y, this.CarPanel.transform.position.z);
	}

	public GameObject CarPanel;

	public float deltaX;

	public float minX;

	public float maxX;
}
