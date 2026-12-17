using System;
using UnityEngine;

public class CustomTerrainScriptAtsV2 : MonoBehaviour
{
	private void Start()
	{
		Terrain terrain = (Terrain)base.GetComponent(typeof(Terrain));
		if (this.Bump0)
		{
			Shader.SetGlobalTexture("_BumpMap0", this.Bump0);
		}
		if (this.Bump1)
		{
			Shader.SetGlobalTexture("_BumpMap1", this.Bump1);
		}
		if (this.Bump2)
		{
			Shader.SetGlobalTexture("_BumpMap2", this.Bump2);
		}
		if (this.Bump3)
		{
			Shader.SetGlobalTexture("_BumpMap3", this.Bump3);
		}
		Shader.SetGlobalFloat("_Tile0", this.Tile0);
		Shader.SetGlobalFloat("_Tile1", this.Tile1);
		Shader.SetGlobalFloat("_Tile2", this.Tile2);
		Shader.SetGlobalFloat("_Tile3", this.Tile3);
		this.terrainSizeX = terrain.terrainData.size.x;
		this.terrainSizeZ = terrain.terrainData.size.z;
		Shader.SetGlobalFloat("_TerrainX", this.terrainSizeX);
		Shader.SetGlobalFloat("_TerrainZ", this.terrainSizeZ);
	}

	public Texture2D Bump0;

	public Texture2D Bump1;

	public Texture2D Bump2;

	public Texture2D Bump3;

	public float Tile0;

	public float Tile1;

	public float Tile2;

	public float Tile3;

	public float terrainSizeX;

	public float terrainSizeZ;
}
