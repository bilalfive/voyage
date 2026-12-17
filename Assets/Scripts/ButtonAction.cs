using System;
using UnityEngine;
using UnityEngine.Events;

public class ButtonAction : MonoBehaviour
{
	private void OnClick()
	{
		this.action.Invoke();
	}

	public UnityEvent action;
}
