using System;
using UnityEngine;

namespace Cubemapper
{
	[Serializable]
	public class ReflectionTarget
	{
		public GameObject m_GameObject;

		public Renderer m_Renderer;

		public Material[] m_Materials;

		public CubemapUser m_Userscript;
	}
}
