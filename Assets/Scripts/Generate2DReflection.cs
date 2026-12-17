using System;
using UnityEngine;

public class Generate2DReflection : MonoBehaviour
{
	private void Start()
	{
		this.reflectingMaterial.SetTexture("_Cube", this.staticCubemap);
	}

	private void LateUpdate()
	{
		if (!this.useRealtimeReflection)
		{
			return;
		}
		if (Application.platform != RuntimePlatform.WindowsEditor && Application.platform != RuntimePlatform.WindowsPlayer)
		{
			this.UpdateReflection();
		}
	}

	private void OnDisable()
	{
		if (this.rtex)
		{
			UnityEngine.Object.Destroy(this.rtex);
		}
		this.reflectingMaterial.SetTexture("_Cube", this.staticCubemap);
	}

	private void UpdateReflection()
	{
		if (!this.rtex)
		{
			this.rtex = new RenderTexture(this.textureSize, this.textureSize, 16);
			this.rtex.hideFlags = HideFlags.HideAndDontSave;
			this.rtex.isPowerOfTwo = true;
			this.rtex.isCubemap = true;
			this.rtex.useMipMap = false;
			this.rtex.Create();
			this.reflectingMaterial.SetTexture("_Cube", this.rtex);
		}
		if (!this.cam)
		{
			this.cam = new GameObject("CubemapCamera", new Type[]
			{
				typeof(Camera)
			})
			{
				hideFlags = HideFlags.HideAndDontSave
			}.GetComponent<Camera>();
			this.cam.farClipPlane = 150f;
			this.cam.enabled = false;
			this.cam.cullingMask = this.mask;
		}
		this.cam.transform.position = Camera.main.transform.position;
		this.cam.transform.rotation = Camera.main.transform.rotation;
		this.cam.RenderToCubemap(this.rtex, 63);
	}

	public bool useRealtimeReflection;

	public int textureSize = 128;

	public LayerMask mask = 1;

	private Camera cam;

	public RenderTexture rtex;

	public Material reflectingMaterial;

	public Texture staticCubemap;
}
