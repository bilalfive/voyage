using System;
using UnityEngine;

public class RotatePivot180 : MonoBehaviour
{
	private void Awake()
	{
		this.Rotation = Quaternion.AngleAxis(180f, Vector3.up);
		Mesh mesh = base.GetComponent<MeshFilter>().mesh;
		Vector3[] vertices = mesh.vertices;
		int i = 0;
		while (i < vertices.Length)
		{
			vertices[i] = this.Rotation * vertices[i];
			i++;
			mesh.vertices = vertices;
			mesh.RecalculateNormals();
		}
	}

	private Quaternion Rotation;
}
