using System;
using UnityEngine;

public class ExiAnimateMaterial : MonoBehaviour
{
	private void Update()
	{
		this.offset1 += this.Group1_AnimationDirection * Time.deltaTime;
		this.offset2 += this.Group2_AnimationDirection * Time.deltaTime;
		this.offset3 += this.Group3_AnimationDirection * Time.deltaTime;
		foreach (Material material in this.materialsGroup1)
		{
			material.SetTextureOffset("_MainTex", this.offset1);
		}
		foreach (Material material2 in this.materialsGroup2)
		{
			material2.SetTextureOffset("_MainTex", this.offset2);
		}
		foreach (Material material3 in this.materialsGroup3)
		{
			material3.SetTextureOffset("_MainTex", this.offset3);
		}
	}

	public Material[] materialsGroup1;

	public Material[] materialsGroup2;

	public Material[] materialsGroup3;

	public Vector2 Group1_AnimationDirection;

	public Vector2 Group2_AnimationDirection;

	public Vector2 Group3_AnimationDirection;

	private Vector2 offset1;

	private Vector2 offset2;

	private Vector2 offset3;
}
