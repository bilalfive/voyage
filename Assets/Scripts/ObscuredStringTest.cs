using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class ObscuredStringTest : MonoBehaviour
{
	private void Start()
	{
		UnityEngine.Debug.Log("===== ObscuredStringTest =====\n");
		ObscuredString.SetNewCryptoKey("I LOVE MY GIRL");
		this.cleanString = "Try Goscurry! Or better buy it!";
		UnityEngine.Debug.Log("Original string:\n" + this.cleanString);
		this.obscuredString = this.cleanString;
		UnityEngine.Debug.Log("How your string is stored in memory when obscured:\n" + this.obscuredString.GetEncrypted());
		this.obscuredString = (this.cleanString = string.Empty);
	}

	public void UseRegular()
	{
		this.useRegular = true;
		this.cleanString = "Hey, you can easily change me in memory!";
		this.obscuredString = string.Empty;
		UnityEngine.Debug.Log("Try to change this string in memory:\n" + this.cleanString);
	}

	public void UseObscured()
	{
		this.useRegular = false;
		this.obscuredString = "Hey, you can't change me in memory!";
		this.cleanString = string.Empty;
		UnityEngine.Debug.Log("Try to change this string in memory:\n" + this.obscuredString);
	}

	internal string cleanString;

	internal ObscuredString obscuredString;

	internal bool useRegular;
}
