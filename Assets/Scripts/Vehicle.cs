using System;
using UnityEngine;

public class Vehicle : MonoBehaviour
{
	public void Init()
	{
		this.lm = 0;
		this.tr = base.transform;
		this.min_speed /= 3.6f;
		this.max_speed /= 3.6f;
		this.startspeed = UnityEngine.Random.Range(this.min_speed, this.max_speed);
		this.speed = this.startspeed;
		GetComponent<Rigidbody>().velocity = this.tr.forward * this.speed;
		this.wheel_circle_length = this.wheels[0].GetComponent<Renderer>().bounds.extents.y * 3.14f;
		this.hw = (Highway)GameObject.Find("highway").GetComponent(typeof(Highway));
		this.nightPrepared = !this.hw.isNight;
	}

	private void CheckLight()
	{
		if (this.hw.isNight != this.nightPrepared)
		{
			for (int i = 0; i < this.lights.Length; i++)
			{
				this.lights[i].gameObject.SetActive(this.hw.isNight);
			}
			this.nightPrepared = this.hw.isNight;
			if (this.hw.isNight)
			{
				GetComponent<Renderer>().material.SetFloat("_EmissionLM", 3f);
			}
			if (!this.hw.isNight)
			{
				GetComponent<Renderer>().material.SetFloat("_EmissionLM", 0f);
			}
		}
	}

	private void RotateWheels()
	{
		for (int i = 0; i < this.wheels.Length; i++)
		{
			this.wheels[i].transform.Rotate(180f * this.speed / this.wheel_circle_length * Time.deltaTime, 0f, 0f);
			this.wheels[i].GetComponent<Renderer>().enabled = (this.pcar_distance < 150f);
		}
	}

	private void CheckOutOfRoad()
	{
		this.pcar_distance = this.tr.position.z - this.hw.car.transform.position.z;
		if (this.hw.car.transform.position.z - this.tr.position.z > 100f)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			Resources.UnloadUnusedAssets();
		}
		if (this.pcar_distance > 600f)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			Resources.UnloadUnusedAssets();
		}
		if (this.tr.position.y < -0.1f)
		{
			this.tr.position = new Vector3(this.tr.position.x, 0f, this.tr.position.z);
		}
	}

	private void FixedUpdate()
	{
		this.speed = Mathf.Abs(GetComponent<Rigidbody>().velocity.z);
		this.rl = new Ray(this.tr.position + Vector3.up, this.tr.forward);
		this.obtacle = Physics.Raycast(this.rl, 5f + 3f * this.speed, this.lm);
		if (this.speed > this.max_speed)
		{
			this.speed -= 5f * Time.deltaTime;
		}
		if (this.obtacle)
		{
			if (this.speed > 0f)
			{
				this.speed -= 45f * Time.deltaTime;
			}
			if (this.speed < 0f)
			{
				this.speed = 0f;
			}
			if (this.signal && !GetComponent<AudioSource>().isPlaying && UnityEngine.Random.Range(0f, 10f) > 9f)
			{
				GetComponent<AudioSource>().Play();
			}
		}
		else if (this.speed < this.startspeed)
		{
			this.speed += 5f * Time.deltaTime;
		}
		GetComponent<Rigidbody>().velocity = this.tr.forward * this.speed;
		this.CheckLight();
		this.RotateWheels();
		this.CheckOutOfRoad();
	}

	public bool signal;

	public float min_speed;

	public float max_speed;

	public Transform[] lights;

	public Transform[] wheels;

	private int material;

	public float speed;

	public float startspeed;

	private Highway hw;

	[HideInInspector]
	public float start_x;

	[HideInInspector]
	public float cur_x;

	public float direction;

	private float wheel_circle_length;

	private bool nightPrepared;

	private Transform tr;

	private bool obtacle;

	private float ab;

	private float pcar_distance;

	private Ray rl;

	private Ray rr;

	private LayerMask lm;
}
