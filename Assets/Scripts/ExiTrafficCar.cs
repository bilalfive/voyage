using System;
using UnityEngine;

public class ExiTrafficCar : MonoBehaviour
{
	private void Update()
	{
		if (this.SqrMagnitudeXZ(this.tr.position, this.hw.PlayerTransform.position) > this.road.MaxDistance)
		{
			this.road.vehicles--;
			UnityEngine.Object.Destroy(base.gameObject);
		}
		this.pcar_distance = this.SqrMagnitudeXZ(this.tr.position, this.hw.PlayerTransform.position);
		this.tr.position += this.tr.forward * this.speed_ms * Time.deltaTime;
	}

	private void Awake()
	{
		this.TerrainLayerMask.value = 1280;
		this.UseLayerMask.value = 394241;
		this.UseLayerMask.value = ~this.UseLayerMask.value;
		this.wheel_circle_length = this.wheels[0].GetComponent<Renderer>().bounds.extents.y * 3.14f;
		this.hw = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
	}

	private void FixedUpdate()
	{
		if (this.valid)
		{
			this.CheckObtacle();
			this.Rule();
			this.Move();
			this.RotateWheels();
			this.CheckVehicleLight();
			this.SetSpeedLimit();
		}
	}

	public void Start()
	{
		this.hw = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		this.tr = base.transform;
		this.navPosition = this.tr.position;
		this.min_speed_ms = this.min_speed_kmh / 3.6f;
		this.max_speed_ms = this.max_speed_kmh / 3.6f;
		this.favorite_speed_ms = UnityEngine.Random.Range(this.min_speed_ms, this.max_speed_ms);
		this.speed_ms = this.favorite_speed_ms;
	}

	public void Init()
	{
		this.nav = this.StartNav;
		this.nextNav = this.nav + this.navDirection;
		this.valid = true;
	}

	private void CheckObtacle()
	{
		this.rl = new Ray(this.tr.position + Vector3.up - Vector3.left * 0.7f, this.tr.forward);
		this.rr = new Ray(this.tr.position + Vector3.up + Vector3.left * 0.7f, this.tr.forward);
		this.obtacle_scan_dist = 15f + 4f * this.speed_ms;
		if (this.obtacle_scan_dist < 5f)
		{
			this.obtacle_scan_dist = 5f;
		}
		this.obtacle = (Physics.Raycast(this.rl, this.obtacle_scan_dist, this.UseLayerMask) || Physics.Raycast(this.rr, this.obtacle_scan_dist, this.UseLayerMask));
		if (this.obtacle)
		{
			if (this.speed_ms > 0f)
			{
				this.brake();
			}
			else if (this.speed_ms < 0f)
			{
				this.accelerate();
			}
		}
		else if (this.speed_ms > this.favorite_speed_ms)
		{
			this.brake();
		}
		else if (this.speed_ms < this.favorite_speed_ms)
		{
			this.accelerate();
		}
	}

	public void SetNextNav()
	{
		this.nav += this.navDirection;
		this.nextNav = this.nav + this.navDirection;
		if (this.navDirection == 1)
		{
			if (this.nav == this.road.Navs.Length - 1)
			{
				this.road.vehicles--;
				this.valid = false;
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
		else if (this.nav == 0)
		{
			this.road.vehicles--;
			this.valid = false;
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void Rule()
	{
		if (this.valid)
		{
			if (Vector3.SqrMagnitude(base.transform.position - this.road.ENavs[this.nextNav].lanes[this.lane].position) < 15f)
			{
				this.SetNextNav();
			}
			else
			{
				this.curAngle = this.AngleDir(base.transform.forward, this.road.ENavs[this.nextNav].lanes[this.lane].position - base.transform.position, Vector3.up);
				Quaternion rotation = this.tr.rotation;
				this.tr.rotation = Quaternion.Lerp(this.tr.rotation, Quaternion.LookRotation(this.road.ENavs[this.nextNav].lanes[this.lane].position - this.tr.position), Time.deltaTime * 2f);
				this.tr.rotation = Quaternion.Lerp(this.tr.rotation, Quaternion.FromToRotation(base.transform.up, this.NormalToGround(this.tr.position)) * this.tr.rotation, Time.deltaTime * 2f);
			}
		}
	}

	private void Move()
	{
		this.SetOnGround();
	}

	private void brake()
	{
		this.speed_ms -= 15f * Time.deltaTime;
		if (this.speed_ms < 0f)
		{
			this.speed_ms = 0f;
		}
	}

	private void accelerate()
	{
		this.speed_ms += Time.deltaTime;
	}

	private void SetSpeedLimit()
	{
		if (this.valid)
		{
			this.favorite_speed_ms = Mathf.Lerp(this.favorite_speed_ms, this.road.ENavs[this.nextNav].Speed_Limit / 3.6f, Time.deltaTime);
		}
	}

	public float AngleDir(Vector3 fwd, Vector3 targetDir, Vector3 up)
	{
		Vector3 lhs = Vector3.Cross(fwd, targetDir);
		return Vector3.Dot(lhs, up);
	}

	public float LimitAbs1(float inAhead)
	{
		if (inAhead < -1f)
		{
			return -1f;
		}
		if (inAhead > -1f)
		{
			return 1f;
		}
		return inAhead;
	}

	private float SqrMagnitudeXZ(Vector3 v1, Vector3 v2)
	{
		return Mathf.Abs(v1.x - v2.x) + Mathf.Abs(v1.z - v2.z);
	}

	protected void SetOnGround()
	{
		Ray ray = new Ray(new Vector3(base.transform.position.x, base.transform.position.y + 5f, base.transform.position.z), Vector3.down);
		RaycastHit raycastHit;
		if (Physics.Raycast(ray, out raycastHit, 100f, this.TerrainLayerMask))
		{
			base.transform.position = new Vector3(base.transform.position.x, raycastHit.point.y + 0.02f, base.transform.position.z);
		}
	}

	protected Vector3 NormalToGround(Vector3 point)
	{
		Ray ray = new Ray(new Vector3(point.x, point.y + 20f, point.z), Vector3.down);
		RaycastHit raycastHit;
		Physics.Raycast(ray, out raycastHit, 100f, this.TerrainLayerMask);
		return raycastHit.normal;
	}

	private void RotateWheels()
	{
		for (int i = 0; i < this.wheels.Length; i++)
		{
			this.wheels[i].transform.Rotate(180f * this.speed_ms / this.wheel_circle_length * Time.deltaTime, 0f, 0f);
			this.wheels[i].GetComponent<Renderer>().enabled = (this.pcar_distance < 150f);
		}
	}

	private void CheckVehicleLight()
	{
		if (this.hw.isNight)
		{
			if (!this.SetNight)
			{
				this.TurnLight(true);
			}
		}
		else if (this.SetNight)
		{
			this.TurnLight(false);
		}
	}

	private void TurnLight(bool isOn)
	{
		this.SetNight = isOn;
		if (isOn)
		{
		}
		foreach (Transform transform in this.lights)
		{
			ExiSpriteOpt exiSpriteOpt = (ExiSpriteOpt)transform.gameObject.GetComponent(typeof(ExiSpriteOpt));
			if (isOn)
			{
				exiSpriteOpt.far = 250f;
			}
			else
			{
				exiSpriteOpt.far = 0f;
			}
		}
	}

	public float min_speed_kmh;

	public float max_speed_kmh;

	private float min_speed_ms;

	private float max_speed_ms;

	public Transform[] lights;

	public Transform[] wheels;

	private Highway hw;

	private Transform tr;

	[HideInInspector]
	public int StartNav;

	public int navDirection;

	public float curAngle;

	[HideInInspector]
	public float pcar_distance;

	private Ray rl;

	private Ray rr;

	private bool obtacle;

	private float ab;

	private float speed_ms;

	private float favorite_speed_ms;

	private bool valid;

	private int nav;

	private int nextNav;

	private Vector3 navPosition;

	[HideInInspector]
	public ExiRoad road;

	public LayerMask UseLayerMask;

	[HideInInspector]
	public int lane;

	public float ruleK = 1f;

	protected LayerMask TerrainLayerMask;

	private float obtacle_scan_dist;

	private float wheel_circle_length;

	private bool SetNight = true;
}
