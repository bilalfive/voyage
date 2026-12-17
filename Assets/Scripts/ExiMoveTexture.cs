using System;
using UnityEngine;

public class ExiMoveTexture : MonoBehaviour
{
	private void Update()
	{
		foreach (Material material in this.moveTextureMaterials)
		{
			this.offset -= Time.deltaTime / 5f;
			if (this.offset <= -5f)
			{
				this.offset = 0f;
			}
			material.SetTextureOffset("_MainTex", new Vector2(this.offset, 0f));
		}
	}

	public Material[] moveTextureMaterials;

	private float offset;
}
