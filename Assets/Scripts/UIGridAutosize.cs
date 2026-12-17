using System;
using UnityEngine;

public class UIGridAutosize : MonoBehaviour
{
	private void Awake()
	{
		this.grid = (UIGrid)base.gameObject.GetComponent(typeof(UIGrid));
		this.panel = (UIPanel)base.gameObject.transform.parent.gameObject.GetComponent(typeof(UIPanel));
	}

	private void Update()
	{
		this.line_size = Mathf.FloorToInt((this.panel.width - 10f) / this.grid.cellWidth);
		if (this.line_size != this.last_line_size)
		{
			this.line_size = this.last_line_size;
			this.grid.maxPerLine = Mathf.FloorToInt((this.panel.width - 10f) / this.grid.cellWidth);
			this.grid.Reposition();
		}
	}

	private UIGrid grid;

	private UIPanel panel;

	private int line_size;

	private int last_line_size;
}
