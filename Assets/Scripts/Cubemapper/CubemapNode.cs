using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cubemapper
{
	[ExecuteInEditMode]
	public class CubemapNode : MonoBehaviour
	{
		private void Start()
		{
			if (this.previewSphere != null && this.previewSphere.GetComponent<MeshRenderer>())
			{
				this.previewSphere.GetComponent<MeshRenderer>().enabled = false;
			}
			this.bounds = default(Bounds);
			this.bounds.size = this.boxSize;
			this.bounds.center = this.boxOffset + base.transform.position;
		}

		private void OnDrawGizmos()
		{
			Gizmos.DrawIcon(base.transform.position, "cNode.png");
		}

		private void OnDrawGizmosSelected()
		{
			this.DebugBoxArea();
		}

		private void DebugBoxArea()
		{
			if (this.boxSize == Vector3.zero)
			{
				return;
			}
			Color blue = Color.blue;
			blue.a = 0.5f;
			Gizmos.color = blue;
			Gizmos.DrawCube(this.boxOffset + base.transform.position, this.boxSize);
			Gizmos.color = Color.white;
			Gizmos.DrawWireCube(this.boxOffset + base.transform.position, this.boxSize);
		}

		private void UpdateBounds()
		{
			this.bounds.size = this.boxSize;
			this.bounds.center = this.boxOffset + base.transform.position;
		}

		private void GetAndUpdateReflectionTargets()
		{
			this.sceneRenderers = UnityEngine.Object.FindObjectsOfType<Renderer>();
			for (int i = 0; i < this.sceneRenderers.Length; i++)
			{
				Renderer renderer = this.sceneRenderers[i];
				GameObject gameObject = renderer.gameObject;
				if (gameObject != null && renderer != null && gameObject.activeInHierarchy && this.previewSphere != null && renderer.gameObject.name != this.previewSphere.name && this.bounds.Intersects(renderer.bounds))
				{
					Material[] array = (!Application.isPlaying || !this.m_ReflectionTargets_InstantiateMaterials) ? renderer.sharedMaterials : renderer.materials;
					List<Material> list = new List<Material>();
					foreach (Material material in array)
					{
						if (material != null && material.HasProperty("_Cube"))
						{
							list.Add(material);
						}
					}
					if (list.Count >= 1)
					{
						bool flag = false;
						int index = 0;
						for (int k = 0; k < this.reflectionTargets.Count; k++)
						{
							if (this.reflectionTargets[k].m_GameObject == renderer.gameObject)
							{
								index = k;
								flag = true;
								break;
							}
						}
						if (flag)
						{
							ReflectionTarget reflectionTarget = this.reflectionTargets[index];
							reflectionTarget.m_GameObject = gameObject;
							reflectionTarget.m_Renderer = renderer;
							reflectionTarget.m_Materials = list.ToArray();
							reflectionTarget.m_Userscript = ((!(renderer.gameObject.GetComponent<CubemapUser>() == null)) ? renderer.gameObject.GetComponent<CubemapUser>() : renderer.gameObject.AddComponent<CubemapUser>());
							reflectionTarget.m_Userscript.startupSwap = this.m_ReflectionTargets_StartupSwap;
							reflectionTarget.m_Userscript.instantiateMaterials = this.m_ReflectionTargets_InstantiateMaterials;
							reflectionTarget.m_Userscript.realtimeSwitching = this.m_ReflectionTargets_RealtimeSwitching;
							reflectionTarget.m_Userscript.compatibleMaterials = reflectionTarget.m_Materials;
						}
						else
						{
							ReflectionTarget reflectionTarget = new ReflectionTarget();
							reflectionTarget.m_GameObject = gameObject;
							reflectionTarget.m_Renderer = renderer;
							reflectionTarget.m_Materials = list.ToArray();
							reflectionTarget.m_Userscript = ((!(renderer.gameObject.GetComponent<CubemapUser>() == null)) ? renderer.gameObject.GetComponent<CubemapUser>() : renderer.gameObject.AddComponent<CubemapUser>());
							reflectionTarget.m_Userscript.startupSwap = this.m_ReflectionTargets_StartupSwap;
							reflectionTarget.m_Userscript.instantiateMaterials = this.m_ReflectionTargets_InstantiateMaterials;
							reflectionTarget.m_Userscript.realtimeSwitching = this.m_ReflectionTargets_RealtimeSwitching;
							reflectionTarget.m_Userscript.compatibleMaterials = reflectionTarget.m_Materials;
							this.reflectionTargets.Add(reflectionTarget);
						}
						if (!Application.isPlaying && this.cubemap != null)
						{
							for (int l = 0; l < list.Count; l++)
							{
								if (list[l].GetTexture("_Cube") == null || list[l].GetTexture("_Cube") != this.cubemap)
								{
									list[l].SetTexture("_Cube", this.cubemap);
								}
							}
						}
					}
				}
				else
				{
					for (int m = 0; m < this.reflectionTargets.Count; m++)
					{
						ReflectionTarget reflectionTarget = this.reflectionTargets[m];
						if (reflectionTarget.m_GameObject == null || reflectionTarget.m_GameObject == gameObject || reflectionTarget.m_Renderer == null || reflectionTarget.m_Renderer == renderer)
						{
							this.reflectionTargets.RemoveAt(m);
						}
					}
				}
			}
		}

		private void SyncWithReflectionProbe()
		{
		}

		private void Update()
		{
			this.UpdateBounds();
		}

		private void LateUpdate()
		{
			this.GetAndUpdateReflectionTargets();
		}

		public bool allowGeneratePNG = true;

		public bool allowCubemapGeneration = true;

		public bool allowAssign = true;

		public bool overrideResolution;

		public int resolution = 32;

		public float blendRadius;

		public bool livePreview;

		public Cubemap cubemap;

		public CubemapNode.ReflectionType blendType;

		public Vector3 boxSize = new Vector3(10f, 10f, 10f);

		public Vector3 boxOffset;

		public Bounds bounds;

		public List<ReflectionTarget> reflectionTargets = new List<ReflectionTarget>();

		public bool m_ReflectionTargets_StartupSwap = true;

		public bool m_ReflectionTargets_InstantiateMaterials = true;

		public bool m_ReflectionTargets_RealtimeSwitching = true;

		private Renderer[] sceneRenderers;

		public GameObject previewSphere;

		private bool allowPreview;

		private RenderTexture previewTexture;

		private Material previewMaterial;

		private Camera previewCamera;

		private MeshRenderer previewRenderer;

		public enum ReflectionType
		{
			Realtime,
			BoxProjection,
			Custom
		}
	}
}
