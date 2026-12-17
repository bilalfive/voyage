using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class Map : MonoBehaviour
{
	private void Start()
	{
		this.gameCompleted = (ObscuredPrefs.GetInt("GameCompleted", 0) == 1);
		this.lang = PlayerPrefs.GetString("Lang", "EN");
		this.lev = ObscuredPrefs.GetInt("Level", 1);
		UnityEngine.Debug.Log(this.lev);
		this.tap_rect = new Rect(160f, (float)(Screen.height - 100), 460f, 34f);
		this.youare_rect = new Rect((float)Screen.width * GameObject.Find("Level" + this.lev.ToString()).transform.position.x / 1037f - 5f, (float)Screen.height * GameObject.Find("Level" + this.lev.ToString()).transform.position.y / 577f - 50f, 234f, 71f);
	}

	private void OnGUI()
	{
		if (this.lang == "EN")
		{
			GUI.DrawTexture(this.youare_rect, this.youare_en);
		}
		if (this.lang == "RU")
		{
			GUI.DrawTexture(this.youare_rect, this.youare_ru);
		}
		if (Time.timeSinceLevelLoad > 1f && !this.gameCompleted)
		{
			if (this.lang == "EN")
			{
				GUI.DrawTexture(this.tap_rect, this.tap_en);
			}
			if (this.lang == "RU")
			{
				GUI.DrawTexture(this.tap_rect, this.tap_ru);
			}
		}
		if (this.pressed)
		{
			if (this.lang == "RU")
			{
				GUI.DrawTexture(new Rect((float)(Screen.width - this.load_ru.width) / 2f, (float)(Screen.height - this.load_ru.height) / 2f, (float)this.load_ru.width, (float)this.load_ru.height), this.load_ru);
			}
			if (this.lang == "EN")
			{
				GUI.DrawTexture(new Rect((float)(Screen.width - this.load_en.width) / 2f, (float)(Screen.height - this.load_en.height) / 2f, (float)this.load_en.width, (float)this.load_en.height), this.load_en);
			}
		}
	}

	private void FixedUpdate()
	{
		if (this.pressed)
		{
			return;
		}
		if (Application.platform == RuntimePlatform.WindowsEditor)
		{
			if (UnityEngine.Input.GetKeyUp(KeyCode.Space))
			{
				this.pressed = true;
				string name = "highway" + ObscuredPrefs.GetInt("Level", 1).ToString();
				UnityEngine.SceneManagement.SceneManager.LoadScene(name);
			}
		}
		else if (Application.platform == RuntimePlatform.Android)
		{
			if (this.gameCompleted)
			{
				foreach (Touch touch in Input.touches)
				{
					for (int j = 1; j < 10; j++)
					{
						if (Mathf.Abs(touch.position.x - (float)Screen.width * GameObject.Find("Level" + j.ToString()).transform.position.x / 1037f) + Mathf.Abs(touch.position.y - ((float)Screen.height - (float)Screen.height * GameObject.Find("Level" + j.ToString()).transform.position.y / 577f)) < 40f)
						{
							this.youare_rect = new Rect((float)Screen.width * GameObject.Find("Level" + j.ToString()).transform.position.x / 1037f - 5f, (float)Screen.height * GameObject.Find("Level" + j.ToString()).transform.position.y / 577f - 50f, 234f, 71f);
							ObscuredPrefs.SetInt("Level", j);
							string name2 = "highway" + ObscuredPrefs.GetInt("Level", 1).ToString();
							UnityEngine.SceneManagement.SceneManager.LoadScene(name2);
						}
					}
				}
			}
			else
			{
				foreach (Touch touch2 in Input.touches)
				{
					if (touch2.position.x > 0f && Time.timeSinceLevelLoad > 1f)
					{
						this.pressed = true;
						string name3 = "highway" + ObscuredPrefs.GetInt("Level", 1).ToString();
						UnityEngine.SceneManagement.SceneManager.LoadScene(name3);
					}
				}
			}
		}
	}

	private string lang;

	public Texture2D youare_en;

	public Texture2D youare_ru;

	public Texture2D tap_en;

	public Texture2D tap_ru;

	public Texture2D load_en;

	public Texture2D load_ru;

	private Rect youare_rect;

	private Rect tap_rect;

	private bool pressed;

	private bool gameCompleted;

	private int lev;
}
