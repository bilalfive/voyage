using System;
using UnityEngine;

[ExecuteInEditMode]
public class ExiNav : MonoBehaviour
{
	public int lanesCount = 2;

	public Transform[] lanes;

	private Renderer rend;

	public float Speed_Limit = 80f;
}
