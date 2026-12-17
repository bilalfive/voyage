using System;
using UnityEngine;

public class EasyCloudsAdapter : MonoBehaviour
{
	private void Start()
	{
		this.CloudsEasy = GetComponent<Renderer>().materials[0].shader;
	}

	private void Update()
	{
	}

	private Shader CloudsEasy;
}
