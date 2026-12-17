using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cubemapper
{
	public class CubemapUser : MonoBehaviour
	{
		private void OnDrawGizmos()
		{
			Gizmos.color = Color.green;
			if (this._nearestNode != null)
			{
				Gizmos.DrawLine(base.transform.position, this._nearestNode.transform.position);
			}
			if (this.blendNode1 != null && this.blendNode2 != null)
			{
				Gizmos.DrawLine(base.transform.position, this.blendNode1.transform.position);
				Gizmos.DrawLine(base.transform.position, this.blendNode2.transform.position);
			}
		}

		private void Start()
		{
			this.nodes = this.GetAllNodes();
			if (this.nodes == null)
			{
				UnityEngine.Object.Destroy(base.GetComponent<CubemapUser>());
				return;
			}
			this.supportedSoftBlend = this.HasSoftBlendSupport();
			this.m_Transform = base.transform;
			this.m_Renderer = base.GetComponent<Renderer>();
			if (this.startupSwap || this.realtimeSwitching)
			{
				this._currentNode = this.FindNearestNode();
				base.StartCoroutine(this.SwitchCubemapSimple(this._currentNode));
			}
			if (this.realtimeSwitching)
			{
				base.StartCoroutine("WatchEnviroment");
			}
		}

		private CubemapNode[] GetAllNodes()
		{
			CubemapNode[] array = UnityEngine.Object.FindObjectsOfType(typeof(CubemapNode)) as CubemapNode[];
			return (array.Length != 0) ? array : null;
		}

		private IEnumerator WatchEnviroment()
		{
			for (;;)
			{
				if (this.supportedSoftBlend && this.blendMode == CubemapUser.BlendMode.BoundingBox)
				{
					this._enteredNodes = this.FindEnteredNodes();
					if (this._enteredNodes.Count == 1)
					{
						this.blendNode1 = null;
						this.blendNode2 = null;
						this._nearestNode = this._enteredNodes[0];
						if (this._nearestNode != this._currentNode)
						{
							yield return base.StartCoroutine(this.SwitchCubemapSimple(this._nearestNode));
							this._currentNode = this._nearestNode;
						}
					}
					else if (this._enteredNodes.Count > 1)
					{
						this.blendNode1 = this._enteredNodes[0];
						this.blendNode2 = this._enteredNodes[1];
						float dist = Vector3.Distance(this.m_Transform.position, this.blendNode1.transform.position);
						float dist2 = Vector3.Distance(this.m_Transform.position, this.blendNode2.transform.position);
						this._nearestNode = ((dist >= dist2) ? this.blendNode2 : this.blendNode1);
						if (this._nearestNode != this._currentNode)
						{
							yield return base.StartCoroutine(this.SwitchCubemapSimple(this._nearestNode));
							this._currentNode = this._nearestNode;
						}
					}
				}
				else
				{
					this._nearestNode = this.FindNearestNode();
					if (this._nearestNode != this._currentNode)
					{
						yield return base.StartCoroutine(this.SwitchCubemapSimple(this._nearestNode));
						this._currentNode = this._nearestNode;
					}
				}
				yield return new WaitForEndOfFrame();
			}
			yield break;
		}

		private IEnumerator SwitchCubemapSimple(CubemapNode targetNode)
		{
			this._targetCubemap = targetNode.cubemap;
			if (this.supportedSoftBlend)
			{
				bool isFading = true;
				float elapsedTime = 0f;
				float curBlend = 0f;
				this.SetBlendFloat(curBlend);
				this.SetCubemapToMaterials("_Cube2", this._targetCubemap);
				while (isFading)
				{
					elapsedTime += Time.deltaTime;
					if (elapsedTime >= this.fadeTime || curBlend >= 1f)
					{
						curBlend = 0f;
						this._curCubemap = this._targetCubemap;
						this.SetCubemapToMaterials("_Cube", this._curCubemap);
						this.SetCubemapToMaterials("_Cube2", null);
						isFading = false;
					}
					else
					{
						curBlend = Mathf.Lerp(curBlend, 1f, elapsedTime / this.fadeTime);
					}
					this.SetBlendFloat(curBlend);
					yield return null;
				}
			}
			else
			{
				this.SetCubemapToMaterials("_Cube", this._targetCubemap);
			}
			yield return null;
			yield break;
		}

		private CubemapNode FindNearestNode()
		{
			CubemapNode result = null;
			float num = float.PositiveInfinity;
			Vector3 position = this.m_Transform.position;
			for (int i = 0; i < this.nodes.Length; i++)
			{
				float num2 = Vector3.Distance(this.nodes[i].transform.position, position);
				if (num2 < num && this.nodes[i].cubemap != null)
				{
					result = this.nodes[i];
					num = num2;
				}
			}
			return result;
		}

		private List<CubemapNode> FindEnteredNodes()
		{
			List<CubemapNode> list = new List<CubemapNode>();
			for (int i = 0; i < this.nodes.Length; i++)
			{
				if (this.nodes[i].cubemap != null && this.m_Renderer != null && this.m_Renderer.bounds.Intersects(this.nodes[i].bounds))
				{
					list.Add(this.nodes[i]);
				}
			}
			return list;
		}

		public void VerifyShaderCubemapSupport(Renderer[] renderers)
		{
			bool flag = false;
			if (renderers != null)
			{
				foreach (Renderer renderer in renderers)
				{
					Material[] array = (!this.instantiateMaterials) ? renderer.sharedMaterials : renderer.materials;
					foreach (Material material in array)
					{
						if (material.HasProperty("_Cube"))
						{
							flag = true;
						}
						if (material.HasProperty("_Cube2"))
						{
							this.supportedSoftBlend = true;
						}
					}
				}
				if (!flag)
				{
					UnityEngine.Debug.LogError(base.gameObject.name.ToString() + " is a Cubemap User, but no Materials have a _Cube property for attaching Cubemaps!");
					UnityEngine.Object.Destroy(base.GetComponent<CubemapUser>());
				}
			}
			else
			{
				UnityEngine.Debug.LogError("No renderer found for object" + base.gameObject.name.ToString());
				UnityEngine.Object.Destroy(base.GetComponent<CubemapUser>());
			}
		}

		public bool HasSoftBlendSupport()
		{
			bool result = false;
			if (this.compatibleMaterials == null || this.compatibleMaterials.Length == 0)
			{
				result = false;
			}
			else
			{
				for (int i = 0; i < this.compatibleMaterials.Length; i++)
				{
					Material material = this.compatibleMaterials[i];
					if (material.HasProperty("_Cube2"))
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}

		public void SetCubemapToMaterials(string property, Cubemap c)
		{
			for (int i = 0; i < this.compatibleMaterials.Length; i++)
			{
				if (this.compatibleMaterials[i].HasProperty(property))
				{
					this.compatibleMaterials[i].SetTexture(property, c);
					this._curCubemap = c;
				}
			}
		}

		private void SetBlendFloat(float value)
		{
			for (int i = 0; i < this.compatibleMaterials.Length; i++)
			{
				if (this.compatibleMaterials[i].HasProperty("_Blend"))
				{
					this.compatibleMaterials[i].SetFloat("_Blend", value);
				}
			}
		}

		public bool startupSwap = true;

		public bool realtimeSwitching;

		public bool instantiateMaterials;

		public CubemapUser.BlendMode blendMode = CubemapUser.BlendMode.BoundingBox;

		public Material[] compatibleMaterials = new Material[0];

		private CubemapNode[] nodes;

		private Transform m_Transform;

		private Renderer m_Renderer;

		public bool supportedSoftBlend;

		private CubemapNode _currentNode;

		private CubemapNode _nearestNode;

		private float fadeTime = 1f;

		private Cubemap _curCubemap;

		private Cubemap _targetCubemap;

		private List<CubemapNode> _enteredNodes = new List<CubemapNode>();

		private CubemapNode blendNode1;

		private CubemapNode blendNode2;

		public enum BlendMode
		{
			DistanceOnly,
			BoundingBox
		}
	}
}
