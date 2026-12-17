using System;
using UnityEngine;

[ExecuteInEditMode]
public class ExiFence : MonoBehaviour
{
	private void Start()
	{
		if (Application.platform == RuntimePlatform.WindowsEditor)
		{
			this.layerMask = 131072;
			this.layerMask = ~this.layerMask;
			RaycastHit raycastHit;
			if (Physics.Raycast(base.transform.position + Vector3.up * 25f, -45f * base.transform.up, out raycastHit, 45f, this.layerMask))
			{
				base.transform.position = raycastHit.point;
			}
		}
	}

	private void Update()
	{
	}

	private int layerMask;
}
