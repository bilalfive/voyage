using System;
using UnityEngine;

public class TitleLabel : MonoBehaviour
{
	private void Awake()
	{
		this.l = (UILabel)base.gameObject.GetComponent(typeof(UILabel));
	}

	private void Update()
	{
		base.transform.localPosition = base.transform.localPosition + 10f * Vector3.up * Time.deltaTime;
		if (base.transform.localPosition.y > -this.border)
		{
			this.l.color = new Color(1f, 1f, 1f, 1f - (base.transform.localPosition.y + this.border) / 30f);
		}
	}

	private UILabel l;

	public float border = 150f;
}
