using System;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Camera/CameraInfo")]
public class CameraInfo : MonoBehaviour
{
	public static Matrix4x4 ViewMatrix { get; private set; }

	public static Matrix4x4 ProjectionMatrix { get; private set; }

	public static Matrix4x4 ViewProjectionMatrix { get; private set; }

	public static Matrix4x4 PrevViewMatrix { get; private set; }

	public static Matrix4x4 PrevProjectionMatrix { get; private set; }

	public static Matrix4x4 PrevViewProjMatrix { get; private set; }

	protected void Awake()
	{
		this.m_d3d = (SystemInfo.graphicsDeviceVersion.IndexOf("Direct3D") > -1);
		CameraInfo.ViewMatrix = Matrix4x4.identity;
		CameraInfo.ProjectionMatrix = Matrix4x4.identity;
		CameraInfo.ViewProjectionMatrix = Matrix4x4.identity;
		CameraInfo.PrevViewMatrix = Matrix4x4.identity;
		CameraInfo.PrevProjectionMatrix = Matrix4x4.identity;
		CameraInfo.PrevViewProjMatrix = Matrix4x4.identity;
		this.UpdateCurrentMatrices();
	}

	protected void Update()
	{
		CameraInfo.PrevViewMatrix = CameraInfo.ViewMatrix;
		CameraInfo.PrevProjectionMatrix = CameraInfo.ProjectionMatrix;
		CameraInfo.PrevViewProjMatrix = CameraInfo.ViewProjectionMatrix;
		this.UpdateCurrentMatrices();
	}

	private void UpdateCurrentMatrices()
	{
		CameraInfo.ViewMatrix = GetComponent<Camera>().worldToCameraMatrix;
		Matrix4x4 projectionMatrix = GetComponent<Camera>().projectionMatrix;
		if (this.m_d3d)
		{
			for (int i = 0; i < 4; i++)
			{
				projectionMatrix[1, i] = -projectionMatrix[1, i];
			}
			for (int j = 0; j < 4; j++)
			{
				projectionMatrix[2, j] = projectionMatrix[2, j] * 0.5f + projectionMatrix[3, j] * 0.5f;
			}
		}
		CameraInfo.ProjectionMatrix = projectionMatrix;
		CameraInfo.ViewProjectionMatrix = CameraInfo.ProjectionMatrix * CameraInfo.ViewMatrix;
	}

	private bool m_d3d;
}
