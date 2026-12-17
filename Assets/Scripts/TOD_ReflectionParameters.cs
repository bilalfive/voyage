using System;
using UnityEngine;

[Serializable]
public class TOD_ReflectionParameters
{
	[Tooltip("Reflection probe mode.")]
	public TOD_ReflectionType Mode;

	[TOD_Min(0f)]
	[Tooltip("Refresh interval of the reflection cubemap in seconds.")]
	public float UpdateInterval = 1f;
}
