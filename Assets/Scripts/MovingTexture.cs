using System;
using UnityEngine;

public class MovingTexture : MonoBehaviour
{
	private void Start()
	{
		this.movMat = base.gameObject.GetComponent<Renderer>().sharedMaterial;
	}

	private void Update()
	{
		this.offset -= this.speed * Time.deltaTime / 50f;
		if (this.offset <= -5f)
		{
			this.offset = 0f;
		}
		this.movMat.SetTextureOffset("_MainTex", new Vector2(this.offset, 0f));
		this.movMat.SetTextureOffset("_BumpMap", new Vector2(this.offset, 0f));
	}

	private float offset;

	private Material movMat;

	public float speed = 1f;
}
