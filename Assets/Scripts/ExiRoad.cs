using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

[ExecuteInEditMode]
public class ExiRoad : MonoBehaviour
{
	private void Start()
	{
		this.TerrainLayerMask.value = 1024;
		this.hw = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		this.FactoryMode = ObscuredPrefs.GetBool("FactoryMode", false);
		if (this.FactoryMode)
		{
			this.mission_Number = ObscuredPrefs.GetInt("FactoryMission", 10);
			if (this.mission_Number == 6 || this.mission_Number == 7)
			{
				this.useTraffic = true;
			}
		}
		if (Application.isPlaying)
		{
			if (!this.ManualRoad)
			{
				this.InitRoad();
			}
			if (!this.FactoryMode)
			{
				this.AddVehicle();
			}
			for (int i = 0; i < this.ImmediateRandomStart; i++)
			{
				if (!this.FactoryMode)
				{
					this.AddRandomNavVehicle();
				}
			}
		}
	}

	private GameObject FindNearestNav(GameObject fromNav)
	{
		GameObject result = null;
		float num = 100000f;
		float num2 = 100000f;
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			if (transform != fromNav)
			{
				bool flag = true;
				for (int i = 0; i < this.Navs.Length - 1; i++)
				{
					if (transform == this.Navs[i])
					{
						flag = false;
					}
				}
				if (flag)
				{
					num = (fromNav.transform.position - transform.position).sqrMagnitude;
				}
				if (num < num2)
				{
					num2 = num;
					result = transform.gameObject;
				}
			}
		}
		return result;
	}

	private void InitRoad()
	{
		this.Navs = new Transform[base.transform.childCount - base.transform.Find("Nav0").childCount + 1];
		this.ENavs = new ExiNav[this.Navs.Length];
		this.Navs[0] = base.transform.Find("Nav0");
		this.ENavs[0] = (ExiNav)this.Navs[0].gameObject.GetComponent(typeof(ExiNav));
		for (int i = 1; i < this.Navs.Length; i++)
		{
			this.Navs[i] = this.FindNearestNav(this.Navs[i - 1].gameObject).transform;
		}
		for (int j = 0; j < this.Navs.Length; j++)
		{
			if (j == 0)
			{
				this.en1 = (ExiNav)this.Navs[j].gameObject.GetComponent(typeof(ExiNav));
			}
			ExiNav exiNav = (ExiNav)this.Navs[j].gameObject.GetComponent(typeof(ExiNav));
			this.ENavs[j] = (ExiNav)this.Navs[j].gameObject.GetComponent(typeof(ExiNav));
			this.lanesCount = this.Navs[0].childCount;
			exiNav.lanes = new Transform[this.lanesCount];
			if (j == 0)
			{
				for (int k = 0; k < this.lanesCount; k++)
				{
					if (this.Navs[0].transform.Find("LaneForward" + k.ToString()))
					{
						this.forwardlanes = k;
					}
				}
				for (int l = 0; l < this.lanesCount; l++)
				{
					exiNav.lanes[l] = this.Navs[j].transform.GetChild(l);
					if (this.Navs[0].Find("LaneBack1"))
					{
						this.TwoWayRoad = true;
					}
				}
			}
			else
			{
				for (int m = 0; m < this.lanesCount; m++)
				{
					exiNav.lanes[m] = this.Navs[j].GetChild(m);
				}
			}
		}
		this.LanesDirection = new int[this.Navs[0].transform.childCount];
		for (int n = 0; n < this.lanesCount; n++)
		{
			if (this.ENavs[0].lanes[n].gameObject.name.Contains("Forward"))
			{
				this.LanesDirection[n] = 1;
			}
			else
			{
				this.LanesDirection[n] = -1;
			}
		}
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
		}
	}

	private void CreateRoadFromNavsM()
	{
		this.Navs = new Transform[base.transform.childCount];
		this.ENavs = new ExiNav[this.Navs.Length];
		this.Navs[0] = base.transform.Find("Nav0");
		this.ENavs[0] = (ExiNav)this.Navs[0].gameObject.GetComponent(typeof(ExiNav));
		for (int i = 1; i < this.Navs.Length; i++)
		{
			this.Navs[i] = this.FindNearestNav(this.Navs[i - 1].gameObject).transform;
		}
		for (int j = 0; j < this.Navs.Length; j++)
		{
			this.Navs[j].gameObject.name = "Nav" + j.ToString();
			this.SetOnGround(this.Navs[j]);
		}
		for (int k = 1; k < this.Navs.Length; k++)
		{
			this.DestroyAllChildren(this.Navs[k]);
		}
		for (int l = 0; l < this.Navs.Length; l++)
		{
			if (l == 0)
			{
				this.en1 = (ExiNav)this.Navs[l].gameObject.GetComponent(typeof(ExiNav));
			}
			ExiNav exiNav = (ExiNav)this.Navs[l].gameObject.GetComponent(typeof(ExiNav));
			this.ENavs[l] = (ExiNav)this.Navs[l].gameObject.GetComponent(typeof(ExiNav));
			this.lanesCount = this.Navs[0].childCount;
			exiNav.lanes = new Transform[this.lanesCount];
			if (l == 0)
			{
				for (int m = 0; m < this.lanesCount; m++)
				{
					if (this.Navs[0].transform.Find("LaneForward" + m.ToString()))
					{
						this.forwardlanes = m;
					}
				}
				for (int n = 0; n < this.lanesCount; n++)
				{
					exiNav.lanes[n] = this.Navs[l].transform.GetChild(n);
					if (this.Navs[0].Find("LaneBack1"))
					{
						this.TwoWayRoad = true;
					}
				}
			}
			else
			{
				for (int num = 0; num < this.lanesCount; num++)
				{
					GameObject gameObject = new GameObject(this.en1.lanes[num].gameObject.name);
					gameObject.transform.parent = this.Navs[l];
					gameObject.transform.localPosition = this.en1.lanes[num].transform.localPosition;
					exiNav.lanes[num] = this.Navs[l].GetChild(num);
					this.SetOnGround(gameObject.transform);
				}
			}
		}
		for (int num2 = 0; num2 < base.transform.childCount; num2++)
		{
			if (num2 < this.Navs.Length - 1)
			{
				this.Navs[num2].forward = this.Navs[num2 + 1].position - this.Navs[num2].position;
			}
		}
		this.LanesDirection = new int[this.Navs[0].transform.childCount];
		for (int num3 = 0; num3 < this.lanesCount; num3++)
		{
			if (this.ENavs[0].lanes[num3].gameObject.name.Contains("Forward"))
			{
				this.LanesDirection[num3] = 1;
			}
			else
			{
				this.LanesDirection[num3] = -1;
			}
		}
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			transform.gameObject.GetComponent<Renderer>().enabled = false;
		}
	}

	private void Update()
	{
		if (Application.platform == RuntimePlatform.WindowsEditor && !Application.isPlaying)
		{
			if (this.CreateRoadFromNavs)
			{
				this.CreateRoadFromNavs = false;
				this.CreateRoadFromNavsM();
			}
			if (this.PutNavsInArray)
			{
				this.PutNavsInArray = false;
				this.PutNavsInArrayM();
			}
		}
		else if (Application.isPlaying && (!this.FactoryMode || this.useTraffic) && Time.timeSinceLevelLoad - this.LastVehicleAddTime > this.VehicleAddInterval)
		{
			this.LastVehicleAddTime = Time.timeSinceLevelLoad;
			this.AddRandomNavVehicleNearPlayer();
		}
	}

	private void PutNavsInArrayM()
	{
		this.ENavs = new ExiNav[this.Navs.Length];
		this.Navs[0] = base.transform.Find("Nav0");
		this.ENavs[0] = (ExiNav)this.Navs[0].gameObject.GetComponent(typeof(ExiNav));
		for (int i = 1; i < this.Navs.Length; i++)
		{
			this.Navs[i] = base.transform.Find("Nav" + i.ToString());
		}
		for (int j = 0; j < this.Navs.Length; j++)
		{
			if (j == 0)
			{
				this.en1 = (ExiNav)this.Navs[j].gameObject.GetComponent(typeof(ExiNav));
			}
			ExiNav exiNav = (ExiNav)this.Navs[j].gameObject.GetComponent(typeof(ExiNav));
			this.ENavs[j] = (ExiNav)this.Navs[j].gameObject.GetComponent(typeof(ExiNav));
			this.lanesCount = this.Navs[0].childCount;
		}
		this.LanesDirection = new int[this.Navs[0].transform.childCount];
		for (int k = 0; k < this.lanesCount; k++)
		{
			if (this.ENavs[0].lanes[k].gameObject.name.Contains("Forward"))
			{
				this.LanesDirection[k] = 1;
			}
			else
			{
				this.LanesDirection[k] = -1;
			}
		}
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			transform.gameObject.GetComponent<Renderer>().enabled = false;
		}
	}

	private void AddRandomNavVehicleNearPlayer()
	{
		bool flag = false;
		int num = 1;
		int lane = this.newRandomLaneNumber();
		Vector3 velocity = this.hw.car.GetComponent<Rigidbody>().velocity;
		for (int i = 1; i < this.Navs.Length - 1; i++)
		{
			this.dst = this.SqrMagnitudeXZ(this.Navs[i].position, this.hw.PlayerTransform.position);
			if (this.dst > this.MinDistance && this.dst < this.MaxDistance)
			{
				num = i;
				flag = true;
			}
		}
		if (this.vehicles < this.MaxVehicles && flag)
		{
			lane = UnityEngine.Random.Range(0, this.ENavs[num].lanesCount);
			this.AddVehicle(num, lane);
		}
	}

	private void AddVehicle(int vnav, int lane)
	{
		Vector3 position;
		if (this.LanesDirection[lane] == 1)
		{
			position = this.ENavs[vnav].lanes[lane].position;
		}
		else
		{
			position = this.ENavs[vnav].lanes[lane].position;
		}
		Transform transform = (Transform)UnityEngine.Object.Instantiate(this.vehicle_sample[this.newVehNumber()]);
		transform.position = position;
		ExiTrafficCar exiTrafficCar = (ExiTrafficCar)transform.gameObject.GetComponent(typeof(ExiTrafficCar));
		if (this.LanesDirection[lane] == 1)
		{
			transform.rotation = this.Navs[vnav].transform.rotation;
			exiTrafficCar.StartNav = vnav;
			exiTrafficCar.navDirection = 1;
		}
		else
		{
			Quaternion rotation = default(Quaternion);
			rotation = this.Navs[vnav].rotation;
			rotation.SetLookRotation(this.Navs[vnav - 1].position - this.Navs[vnav].position);
			transform.rotation = rotation;
			exiTrafficCar.StartNav = vnav;
			exiTrafficCar.navDirection = -1;
		}
		exiTrafficCar.road = this;
		exiTrafficCar.lane = lane;
		exiTrafficCar.Init();
		this.vehicles++;
	}

	private void AddRandomNavVehicle()
	{
		if (this.vehicles < this.MaxVehicles)
		{
			if (this.TwoWayRoad)
			{
			}
			int num = this.newRandomLaneNumber();
			int num2 = UnityEngine.Random.Range(1, this.ENavs.Length - 1);
			Vector3 position;
			if (this.LanesDirection[num] == 1)
			{
				position = this.ENavs[num2].lanes[num].position;
			}
			else
			{
				position = this.ENavs[num2].lanes[num].position;
			}
			Transform transform = (Transform)UnityEngine.Object.Instantiate(this.vehicle_sample[this.newVehNumber()]);
			transform.position = position;
			ExiTrafficCar exiTrafficCar = (ExiTrafficCar)transform.gameObject.GetComponent(typeof(ExiTrafficCar));
			if (this.LanesDirection[num] == 1)
			{
				transform.rotation = this.Navs[num2].transform.rotation;
				exiTrafficCar.StartNav = num2;
				exiTrafficCar.navDirection = 1;
			}
			else
			{
				Quaternion rotation = default(Quaternion);
				rotation = this.Navs[num2].rotation;
				rotation.SetLookRotation(this.Navs[num2 - 1].position - this.Navs[num2].position);
				transform.rotation = rotation;
				exiTrafficCar.StartNav = num2;
				exiTrafficCar.navDirection = -1;
			}
			exiTrafficCar.road = this;
			exiTrafficCar.lane = num;
			exiTrafficCar.Init();
			this.vehicles++;
		}
	}

	private void AddVehicle()
	{
		if (this.vehicles < this.MaxVehicles)
		{
			if (this.TwoWayRoad)
			{
			}
			int num = this.newRandomLaneNumber();
			Vector3 position;
			if (this.LanesDirection[num] == 1)
			{
				position = this.ENavs[0].lanes[num].position;
			}
			else
			{
				position = this.ENavs[this.ENavs.Length - 1].lanes[num].position;
			}
			Transform transform = (Transform)UnityEngine.Object.Instantiate(this.vehicle_sample[this.newVehNumber()]);
			transform.position = position;
			ExiTrafficCar exiTrafficCar = (ExiTrafficCar)transform.gameObject.GetComponent(typeof(ExiTrafficCar));
			if (this.LanesDirection[num] == 1)
			{
				transform.rotation = this.Navs[0].transform.rotation;
				exiTrafficCar.StartNav = 0;
				exiTrafficCar.navDirection = 1;
			}
			else
			{
				Quaternion rotation = default(Quaternion);
				rotation = this.Navs[this.ENavs.Length - 1].rotation;
				rotation.SetLookRotation(this.Navs[this.ENavs.Length - 2].position - this.Navs[this.ENavs.Length - 1].position);
				transform.rotation = rotation;
				exiTrafficCar.StartNav = this.ENavs.Length - 1;
				exiTrafficCar.navDirection = -1;
			}
			exiTrafficCar.road = this;
			exiTrafficCar.lane = num;
			exiTrafficCar.Init();
			this.vehicles++;
		}
	}

	private int newVehNumber()
	{
		return UnityEngine.Random.Range(0, this.vehicle_sample.Length);
	}

	private int newRandomLaneNumber()
	{
		return UnityEngine.Random.Range(0, this.lanesCount);
	}

	private float SqrMagnitudeXZ(Vector3 v1, Vector3 v2)
	{
		return Mathf.Abs(v1.x - v2.x) + Mathf.Abs(v1.z - v2.z);
	}

	public bool OpenedNav(int nav_no)
	{
		for (int i = 0; i < this.ClosedNavs.Length; i++)
		{
			if (this.ClosedNavs[i] == nav_no)
			{
				return false;
			}
		}
		return true;
	}

	public void DestroyAllChildren(Transform tr)
	{
		int childCount = tr.childCount;
		for (int i = 0; i < childCount; i++)
		{
			UnityEngine.Object.DestroyImmediate(tr.GetChild(0).gameObject);
		}
	}

	protected void SetOnGround(Transform pos)
	{
		Ray ray = new Ray(new Vector3(pos.position.x, pos.position.y + 10f, pos.position.z), Vector3.down);
		RaycastHit raycastHit;
		if (Physics.Raycast(ray, out raycastHit, 20f, this.TerrainLayerMask))
		{
			pos.position = new Vector3(pos.position.x, raycastHit.point.y, pos.position.z);
		}
	}

	public Transform[] vehicle_sample;

	public float VehicleAddInterval;

	public int MaxVehicles = 20;

	public bool CreateRoadFromNavs;

	public bool PutNavsInArray;

	public bool ManualRoad;

	[HideInInspector]
	private float LastVehicleAddTime;

	public Transform[] Navs;

	public int lanesCount;

	private int forwardlanes;

	private float laneWidth = 3f;

	private ExiNav en1;

	private bool TwoWayRoad;

	public ExiNav[] ENavs;

	public int[] LanesDirection;

	private Highway hw;

	public int ImmediateRandomStart;

	private float dst;

	public float MinDistance = 400f;

	public float MaxDistance = 800f;

	private bool IncreaseTraffic;

	public int vehicles;

	public int[] ClosedNavs;

	protected LayerMask TerrainLayerMask;

	private bool FactoryMode;

	private bool useTraffic;

	private int mission_Number;
}
