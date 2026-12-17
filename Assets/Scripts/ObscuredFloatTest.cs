using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class ObscuredFloatTest : MonoBehaviour
{
	private void Start()
	{
		UnityEngine.Debug.Log("===== ObscuredFloatTest =====\n");
		ObscuredFloat.SetNewCryptoKey(404);
		this.healthBar = 99.9f;
		UnityEngine.Debug.Log("Original health bar:\n" + this.healthBar);
		this.obscuredHealthBar = this.healthBar;
		UnityEngine.Debug.Log("How your health bar is stored in memory when obscured:\n" + this.obscuredHealthBar.GetEncrypted());
		float num = 100f;
		ObscuredFloat obscuredFloat = 60.3f;
		ObscuredFloat.SetNewCryptoKey(666);
		obscuredFloat = ++obscuredFloat;
		obscuredFloat -= 2f;
		obscuredFloat = --obscuredFloat;
		obscuredFloat = num - obscuredFloat;
		this.obscuredHealthBar = (this.healthBar = 0f);
	}

	public void UseRegular()
	{
		this.useRegular = true;
		this.healthBar += UnityEngine.Random.Range(-10f, 50f);
		this.obscuredHealthBar = 11f;
		UnityEngine.Debug.Log("Try to change this float in memory:\n" + this.healthBar);
	}

	public void UseObscured()
	{
		this.useRegular = false;
		this.obscuredHealthBar += UnityEngine.Random.Range(-10f, 50f);
		this.healthBar = 11f;
		UnityEngine.Debug.Log("Try to change this float in memory:\n" + this.obscuredHealthBar);
	}

	internal float healthBar = 11.4f;

	internal ObscuredFloat obscuredHealthBar = 11.4f;

	internal bool useRegular = true;
}
