using System;
using UnityEngine;

public class SurfaceScript : MonoBehaviour
{
	private void Start()
	{
		Material material;
		if (base.transform.parent.GetComponent<MarkerScript>().objectScript.materialType == 0)
		{
			material = (Material)UnityEngine.Object.Instantiate(Resources.Load("surfaceMaterial", typeof(Material)));
		}
		else
		{
			material = (Material)UnityEngine.Object.Instantiate(Resources.Load("surfaceAlphaMaterial", typeof(Material)));
		}

		var materialColor = material.color;
		materialColor.a = base.transform.parent.GetComponent<MarkerScript>().objectScript.surfaceOpacity;
		base.gameObject.GetComponent<Renderer>().sharedMaterial = material;
	}
}
