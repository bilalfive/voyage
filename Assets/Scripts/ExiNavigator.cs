using System;
using UnityEngine;

public class ExiNavigator : MonoBehaviour
{
	private void Start()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != string.Empty)
		{
			this.levelname = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
		}
		else
		{
			this.levelname = this.debugLevel;
		}
		this.pos = base.transform;
		this.r0 = GameObject.Find("ZeroRef").transform;
		this.r1 = GameObject.Find("NavRef").transform;
		this.x0 = this.r0.position.x;
		this.z0 = this.r0.position.z;
		this.x1 = this.r1.position.x;
		this.z1 = this.r1.position.z;
		if (this.levelname == "way12")
		{
			this.levelname = "way11";
		}
		this.mat = (Material)Resources.Load("Materials/" + this.levelname + "navi", typeof(Material));
		this.screen = base.transform.Find("navi_screen").GetComponent<Renderer>();
		this.screen.material = this.mat;
		this.mesh = base.transform.Find("navi_screen").GetComponent<MeshFilter>().mesh;
		this.uvs = this.mesh.uv;
		this.sv = new Vector2(0.5f, -0.5f);
		this.uvd = new Vector2[4];
		this.uvp = new Vector2[4];
		for (int i = 0; i < 4; i++)
		{
			this.uvd[i] = new Vector2(this.mesh.uv[i].x - 0.5f, this.mesh.uv[i].y - 0.5f) * this.km;
		}
		this.car = base.transform.root;
		base.transform.Find("navi_here").gameObject.SetActive(true);
		base.transform.Find("navi_here").gameObject.SetActive(true);
		this.compass = base.transform.Find("navi_here/compass");
		this.compass_n = base.transform.Find("navi_screen/navi_screen_front_down/navi_north/compass");
		this.service_icon = base.transform.Find("navi_screen/service_icon");
		if (GameObject.Find("AservicePos"))
		{
			this.AServicePos = GameObject.Find("AservicePos").transform.position;
		}
		else
		{
			this.AServicePos = Vector3.zero;
			this.service_icon.gameObject.SetActive(false);
		}
		this.kx = (this.r1.localScale.x - this.r0.localScale.x) / (this.x1 - this.x0);
		this.kz = (this.r1.localScale.z - this.r0.localScale.z) / (this.z1 - this.z0);
		this.compass.gameObject.GetComponent<Renderer>().enabled = true;
		string @string = PlayerPrefs.GetString("Lang", "RU");
		int num;
		if (@string == "RU")
		{
			num = 0;
		}
		else
		{
			num = 1;
		}
		if (!GameObject.Find("highway"))
		{
			base.gameObject.SetActive(false);
			return;
		}
		Highway highway = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		if (num == 1)
		{
			TextMesh textMesh = (TextMesh)base.transform.Find("navi_screen/navi_screen_front_up/txt_caption").gameObject.GetComponent(typeof(TextMesh));
			textMesh.text = highway.caption_en;
		}
		else
		{
			TextMesh textMesh2 = (TextMesh)base.transform.Find("navi_screen/navi_screen_front_up/txt_caption").gameObject.GetComponent(typeof(TextMesh));
			textMesh2.text = highway.caption_ru;
		}
		this.tms = (TextMesh)base.transform.Find("navi_screen/navi_screen_front_down/txt_speed").gameObject.GetComponent(typeof(TextMesh));
		this.tmt = (TextMesh)base.transform.Find("navi_screen/navi_screen_front_down/txt_time").gameObject.GetComponent(typeof(TextMesh));
		this.body = base.transform.root.GetComponent<Rigidbody>();
		this.sky = (TOD_Sky)GameObject.Find("Sky").GetComponent(typeof(TOD_Sky));
		this.compass_n.localEulerAngles = new Vector3(0f, highway.north_angle, 0f);
	}

	private void Update()
	{
		this.x = this.pos.position.x;
		this.z = this.pos.position.z;
		this.mx = this.r0.localScale.x + this.x * this.kx;
		this.mz = -this.r0.localScale.z - this.z * this.kz;
		for (int i = 0; i < 4; i++)
		{
			this.uvs[i] = new Vector2(this.uvd[i].x, this.uvd[i].y) * this.km + new Vector2(this.mx, this.mz);
			this.uvp[i] = new Vector2((this.uvs[i].x - this.r0.localScale.x) / this.kx, (-this.r0.localScale.z - this.uvs[i].y) / this.kz) + new Vector2(this.x0, this.z0);
		}
		if (this.AServicePos.x != 0f)
		{
			this.six = (this.AServicePos.x - this.uvp[0].x) / (this.uvp[1].x - this.uvp[0].x) * 0.159f - 0.0795f;
			this.siy = (this.AServicePos.z - this.uvp[0].y) / (this.uvp[1].y - this.uvp[0].y) * 0.1138f - 0.0569f;
			if (this.six < -0.07f || this.six > 0.07f || this.siy < -0.05f || this.siy > 0.05f)
			{
				this.service_icon.gameObject.SetActive(false);
			}
			else
			{
				this.service_icon.gameObject.SetActive(true);
			}
			this.service_icon.localPosition = new Vector3(this.six, this.siy, this.service_icon.localPosition.z);
		}
		this.mesh.uv = this.uvs;
		this.compass.localEulerAngles = new Vector3(0f, 180f + this.car.rotation.eulerAngles.y, 0f);
		if (Time.timeSinceLevelLoad - this.l_update_time > 1f)
		{
			this.tms.text = Mathf.Round(this.body.velocity.magnitude * 3.6f).ToString();
			this.l_update_time = Time.timeSinceLevelLoad;
			this.tmt.text = Mathf.FloorToInt(this.sky.Cycle.Hour).ToString("00") + ":" + Mathf.Round(60f * (this.sky.Cycle.Hour - Mathf.Floor(this.sky.Cycle.Hour))).ToString("00");
		}
	}

	private Transform r1;

	private Transform r0;

	private Renderer screen;

	private Material mat;

	public string debugLevel;

	private string levelname = "way1";

	private float mx;

	private float mz;

	private float x0;

	private float z0;

	private float x;

	private float z;

	private float x1;

	private float z1;

	public float kx;

	public float kz;

	private Transform pos;

	private Mesh mesh;

	private Vector3[] vertices;

	public float km = 0.5f;

	public Vector2[] uvs;

	public Vector2[] uvd;

	public Vector2[] uvp;

	private Vector2 sv;

	private Transform compass;

	private Transform compass_n;

	private Transform car;

	private float yr;

	private Rigidbody body;

	private TextMesh tms;

	private TextMesh tmt;

	private float l_update_time;

	private TOD_Sky sky;

	private Vector3 AServicePos;

	private Transform service_icon;

	private float six;

	private float siy;
}
