using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class ObscuredIntTest : MonoBehaviour
{
	private void Start()
	{
		UnityEngine.Debug.Log("===== ObscuredIntTest =====\n");
		this.cleanLivesCount = 5;
		UnityEngine.Debug.Log("Original lives count:\n" + this.cleanLivesCount);
		this.obscuredLivesCount = this.cleanLivesCount;
		UnityEngine.Debug.Log("How your lives count is stored in memory when obscured:\n" + this.obscuredLivesCount.GetEncrypted());
		ObscuredInt.SetNewCryptoKey(666);
		ObscuredInt obscuredInt = 100;
		obscuredInt -= 10;
		obscuredInt += 100;
		obscuredInt /= 10;
		ObscuredInt.SetNewCryptoKey(888);
		obscuredInt = ++obscuredInt;
		ObscuredInt.SetNewCryptoKey(999);
		obscuredInt = ++obscuredInt;
		obscuredInt = --obscuredInt;
		UnityEngine.Debug.Log(string.Concat(new object[]
		{
			"Lives count: ",
			obscuredInt,
			" (",
			obscuredInt.ToString("X"),
			"h)"
		}));
	}

	public void UseRegular()
	{
		this.useRegular = true;
		this.cleanLivesCount += UnityEngine.Random.Range(-10, 50);
		this.obscuredLivesCount = 11;
		UnityEngine.Debug.Log("Try to change this int in memory:\n" + this.cleanLivesCount);
	}

	public void UseObscured()
	{
		this.useRegular = false;
		this.obscuredLivesCount += UnityEngine.Random.Range(-10, 50);
		this.cleanLivesCount = 11;
		UnityEngine.Debug.Log("Try to change this int in memory:\n" + this.obscuredLivesCount);
	}

	internal int cleanLivesCount = 11;

	internal ObscuredInt obscuredLivesCount = 11;

	internal bool useRegular;
}
