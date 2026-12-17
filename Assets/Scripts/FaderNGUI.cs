using System;
using UnityEngine;

public class FaderNGUI : MonoBehaviour
{
	private void Start()
	{
		this.fade_time = 0.2f;
		base.gameObject.name = "Fader";
		this.fade_image = (UITexture)base.gameObject.GetComponent(typeof(UITexture));
		this.fade_start_time = 0f;
		RectTransform rectTransform = (RectTransform)base.gameObject.GetComponent(typeof(RectTransform));
		UIAnchor uianchor = (UIAnchor)base.gameObject.GetComponent(typeof(UIAnchor));
	}

	private void Update()
	{
		switch (this.mode)
		{
		case FaderNGUI.UIFaderMode.fmFadeIn:
			this.fade_image.color = new Color(0f, 0f, 0f, 1f - (Time.timeSinceLevelLoad - this.fade_start_time) / this.fade_time);
			if (Time.timeSinceLevelLoad - this.fade_start_time > this.fade_time)
			{
				this.mode = FaderNGUI.UIFaderMode.fmOff;
				this.fade_image.enabled = false;
			}
			break;
		case FaderNGUI.UIFaderMode.fmFadeOut:
			this.fade_image.color = new Color(0f, 0f, 0f, (Time.timeSinceLevelLoad - this.fade_start_time) / this.fade_time);
			if (Time.timeSinceLevelLoad - this.fade_start_time > this.fade_time)
			{
				this.mode = FaderNGUI.UIFaderMode.fmOff;
				if (this.sceneName == "Quit")
				{
					Application.Quit();
				}
				else
				{
					UnityEngine.SceneManagement.SceneManager.LoadScene(this.sceneName);
				}
			}
			break;
		}
	}

	public void FadeOut(string scene)
	{
		if (!this.start_faded)
		{
			this.fade_start_time = Time.timeSinceLevelLoad;
		}
		this.start_faded = true;
		this.sceneName = scene;
		this.mode = FaderNGUI.UIFaderMode.fmFadeOut;
		this.fade_image.enabled = true;
	}

	private FaderNGUI.UIFaderMode mode;

	private string fade_to_scene;

	private float fade_start_time;

	private UITexture fade_image;

	public float fade_time = 0.2f;

	private string sceneName;

	private bool start_faded;

	public enum UIFaderMode
	{
		fmFadeIn,
		fmFadeOut,
		fmOff
	}
}
