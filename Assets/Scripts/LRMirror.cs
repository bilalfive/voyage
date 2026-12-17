using System;
using UnityEngine;

public class LRMirror : MonoBehaviour
{
	private void OnPreCull()
	{
		GetComponent<Camera>().ResetWorldToCameraMatrix();
		GetComponent<Camera>().ResetProjectionMatrix();
		GetComponent<Camera>().projectionMatrix = GetComponent<Camera>().projectionMatrix * Matrix4x4.Scale(new Vector3(-1f, 1f, 1f));
	}

	private void OnPreRender()
	{
		GL.SetRevertBackfacing(true);
	}

	private void OnPostRender()
	{
		GL.SetRevertBackfacing(false);
	}
}
