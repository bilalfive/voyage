using System;
using UnityEngine;

[ExecuteInEditMode]
[Serializable]
public class LightmapperObjectUV : MonoBehaviour
{
	public LightmapperObjectUV()
	{
		this.fudgeScale = 1f;
		this.terrainSize = new Vector3((float)1450, (float)1450, (float)-1450);
	}

	public virtual void Start()
	{
		if (!this.theObject)
		{
			this.theObject = this.transform;
		}
	}

	public virtual void OnRenderObject()
	{
		Vector3 vector = new Vector3(1f / this.terrainSize.x, 1f / this.terrainSize.y, 1f / this.terrainSize.z);
		Matrix4x4 mat = Matrix4x4.TRS(Vector3.Scale(new Vector3(this.theObject.position.x, this.theObject.position.z, this.theObject.position.y), vector), Quaternion.Euler((float)90, (float)0, (float)0) * Quaternion.Inverse(this.theObject.rotation), vector * this.fudgeScale);
		Shader.SetGlobalMatrix("_LightmapMatrix", mat);
	}

	public virtual void Main()
	{
	}

	public float fudgeScale;

	public Transform theObject;

	public Vector3 terrainSize;
}
