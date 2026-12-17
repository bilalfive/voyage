using System;
using UnityEngine;

public class SteerButton : MonoBehaviour
{
	private void OnPress(bool IsPressed)
	{
		if (this.loaded)
		{
			if (this.direction == -1)
			{
				this.ac.left_pressed = IsPressed;
			}
			else
			{
				this.ac.right_pressed = IsPressed;
			}
		}
	}

	public int direction;

	public AxisCarController ac;

	public bool loaded;

	private float newsi;

	private float delta_si;
}
