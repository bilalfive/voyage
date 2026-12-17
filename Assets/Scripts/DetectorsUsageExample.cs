using System;
using CodeStage.AntiCheat.Detectors;
using UnityEngine;
using UnityEngine.Events;

public class DetectorsUsageExample : MonoBehaviour
{
	private void Start()
	{
		SpeedHackDetector.StartDetection(new UnityAction(this.OnSpeedHackDetected));
		InjectionDetector.Instance.autoDispose = true;
		InjectionDetector.Instance.keepAlive = true;
		InjectionDetector.StartDetection(new UnityAction(this.OnInjectionDetected));
		ObscuredCheatingDetector.StartDetection(new UnityAction(this.OnObscuredTypeCheatingDetected));
	}

	private void OnSpeedHackDetected()
	{
		this.speedHackDetected = true;
		UnityEngine.Debug.LogWarning("Speed hack detected!");
	}

	private void OnInjectionDetected()
	{
		this.injectionDetected = true;
		UnityEngine.Debug.LogWarning("Injection detected!");
	}

	private void OnObscuredTypeCheatingDetected()
	{
		this.obscuredTypeCheatDetected = true;
		UnityEngine.Debug.LogWarning("Obscured type cheating detected!");
	}

	[HideInInspector]
	public bool injectionDetected;

	[HideInInspector]
	public bool speedHackDetected;

	[HideInInspector]
	public bool obscuredTypeCheatDetected;
}
