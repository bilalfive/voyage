using System;
using System.Collections;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class ExiServer : MonoBehaviour
{
	private void Start()
	{
	}

	public IEnumerator PostImage(byte[] bytes, string guid)
	{
		WWWForm form = new WWWForm();
		string score = UnityEngine.Random.Range(1000, 100000).ToString();
		string hash = ExiServer.Md5Sum("gY7gUuJ84fvGb_9012pZADfrRjYtR" + score + this.secretKey);
		form.AddField("score", score);
		form.AddField("hash", hash);
		form.AddField("guid", guid);
		form.AddBinaryData("fileUpload", bytes, "screenShot.png", "image/jpg");
		WWW w = new WWW(this.addImageURL, form);
		yield return w;
		UnityEngine.Debug.Log(w.text);
		if (w.error != null)
		{
			MonoBehaviour.print(w.error);
		}
		else
		{
			MonoBehaviour.print("Finished Uploading Screenshot");
		}
		yield break;
	}

	public IEnumerator PostScores(string name, float score, string guid)
	{
		string hash = ExiServer.Md5Sum(string.Concat(new object[]
		{
			"gY7gUuJ84fvGb_9012pZADfrRjYtR",
			name,
			score,
			this.secretKey
		}));
		string post_url = string.Concat(new object[]
		{
			this.addScoreURL,
			"name=",
			WWW.EscapeURL(name),
			"&score=",
			score,
			"&hash=",
			hash,
			"&guid=",
			guid
		});
		WWW hs_post = new WWW(post_url);
		yield return hs_post;
		if (hs_post.error != null)
		{
			MonoBehaviour.print("There was an error posting the high score: " + hs_post.error);
		}
		yield break;
	}

	public IEnumerator GetScores(Text text, string user, string password, int from, Action doLast)
	{
		if (from < 0)
		{
			from = 0;
		}
		WWW hs_get = new WWW(this.highscoreURL + "&from=" + from);
		yield return hs_get;
		if (hs_get.error != null)
		{
			text.text = "There was an error getting the high score: " + hs_get.error;
		}
		else
		{
			text.text = hs_get.text;
		}
		doLast();
		yield break;
	}

	public static string Md5Sum(string strToEncrypt)
	{
		UTF8Encoding utf8Encoding = new UTF8Encoding();
		byte[] bytes = utf8Encoding.GetBytes(strToEncrypt);
		MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] array = md5CryptoServiceProvider.ComputeHash(bytes);
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			text += Convert.ToString(array[i], 16).PadLeft(2, '0');
		}
		return text.PadLeft(32, '0');
	}

	private string secretKey = "yHi8r6n7F35DIoO8bZ07eL";

	private string addScoreURL = "http://existage.com/voyage4/addscore.php?";

	private string highscoreURL = "http://existage.com/voyage4/display.php?";

	private string addImageURL = "http://existage.com/voyage4/addimage.php?";
}
