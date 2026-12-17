using System;
using UnityEngine;

public class DownloadObbExample : MonoBehaviour
{
	private void Start()
	{
		//		this.message.text = "Checking cache..";
		/*if (Application.platform != RuntimePlatform.WindowsEditor)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				this.expPath = GooglePlayDownloader.GetExpansionFilePath();
				if (this.expPath != null)
				{
					this.mainPath = GooglePlayDownloader.GetMainOBBPath(this.expPath);
					if (this.mainPath != null)
					{
						this.message.text = "Cache ok. Loading..";
						this.started = true;
						UnityEngine.SceneManagement.SceneManager.LoadScene(1);
					}
				}
			}
		}*/
		
		UnityEngine.SceneManagement.SceneManager.LoadScene(1);

	}

	private void Update()
	{
		/*float num = 0.75f + 0.25f * Mathf.Sin(Time.timeSinceLevelLoad * 10f);
		this.splash.color = new Color(num, num, num);
		if (this.expPath == null)
		{
			this.message.text = "External storage is not available!";
		}
		else
		{
			this.mainPath = GooglePlayDownloader.GetMainOBBPath(this.expPath);
			if (this.mainPath == null)
			{
				if (!this.started_cache)
				{
					this.message.text = "Downloading cache..";
					this.started_cache = true;
					GooglePlayDownloader.FetchOBB();
				}
			}
			else
			{
				this.expPath = GooglePlayDownloader.GetExpansionFilePath();
				if (this.expPath != null)
				{
					this.mainPath = GooglePlayDownloader.GetMainOBBPath(this.expPath);
					if (this.mainPath != null && !this.started)
					{
						this.started = true;
						UnityEngine.SceneManagement.SceneManager.LoadScene(1);
					}
				}
			}
		}*/
	}

	public UITexture splash;

	public GUIStyle gstyle;

	public GUIStyle bstyle;

	private string expPath;

	private string mainPath;

	private bool started;

	private bool started_cache;

	public UILabel message;
}
