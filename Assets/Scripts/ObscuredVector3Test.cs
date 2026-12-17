using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class ObscuredVector3Test : MonoBehaviour
{
	private void Start()
	{
		UnityEngine.Debug.Log("===== ObscuredVector3Test =====\n");
		ObscuredVector3.SetNewCryptoKey(404);
		this.playerPosition = new Vector3(54.1f, 64.3f, 63.2f);
		UnityEngine.Debug.Log("Original position:\n" + this.playerPosition);
		this.obscuredPlayerPosition = this.playerPosition;
		ObscuredVector3.RawEncryptedVector3 encrypted = this.obscuredPlayerPosition.GetEncrypted();
		UnityEngine.Debug.Log(string.Concat(new object[]
		{
			"How your position is stored in memory when obscured:\n(",
			encrypted.x,
			", ",
			encrypted.y,
			", ",
			encrypted.z,
			")"
		}));
	}

	public void UseRegular()
	{
		this.useRegular = true;
		this.playerPosition += new Vector3(UnityEngine.Random.Range(-10f, 50f), UnityEngine.Random.Range(-10f, 50f), UnityEngine.Random.Range(-10f, 50f));
		this.obscuredPlayerPosition = new Vector3(10.5f, 11.5f, 12.5f);
		UnityEngine.Debug.Log("Try to change this Vector3 in memory:\n" + this.playerPosition);
	}

	public void UseObscured()
	{
		this.useRegular = false;
		this.obscuredPlayerPosition += new Vector3(UnityEngine.Random.Range(-10f, 50f), UnityEngine.Random.Range(-10f, 50f), UnityEngine.Random.Range(-10f, 50f));
		this.playerPosition = new Vector3(10.5f, 11.5f, 12.5f);
		UnityEngine.Debug.Log("Try to change this Vector3 in memory:\n" + this.obscuredPlayerPosition);
	}

	internal Vector3 playerPosition = new Vector3(10.5f, 11.5f, 12.5f);

	internal ObscuredVector3 obscuredPlayerPosition = new Vector3(10.5f, 11.5f, 12.5f);

	internal bool useRegular = true;
}
