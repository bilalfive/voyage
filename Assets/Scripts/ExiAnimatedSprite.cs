using System;
using UnityEngine;

public class ExiAnimatedSprite : MonoBehaviour
{
	private void Awake()
	{
		this.offset = default(Vector2);
		this.mat = base.gameObject.GetComponent<Renderer>().material;
		this.myTransform = base.transform;
		if (!this.cam_transform)
		{
			this.cam_transform = Camera.main.gameObject.transform;
		}
		this.dx = 1f / this.Xframes;
		this.dy = 1f / this.Yframes;
		this.oxi_max = Mathf.RoundToInt(this.Xframes - 1f);
		this.oyi_max = Mathf.RoundToInt(this.Yframes - 1f);
		this.oyi = this.oyi_max;
		this.oy = this.dy * (float)this.oyi_max;
		this.mat.SetTextureScale("_MainTex", new Vector2(this.dx, this.dy));
		this.frame_length = 1f / this.FPS;
		this.max_frame = Mathf.RoundToInt(this.Xframes * this.Yframes - 1f);
	}

	private void Update()
	{
		this.myTransform.LookAt(this.myTransform.position + this.cam_transform.rotation * Vector3.back, this.cam_transform.rotation * Vector3.up);
		if (this.started)
		{
			if (this.frame < this.max_frame)
			{
				if (Time.timeSinceLevelLoad - this.last_frame_time > this.frame_length)
				{
					this.frame++;
					if (this.oxi >= this.oxi_max)
					{
						this.ox = 0f;
						this.oy -= this.dy;
						this.oxi = 0;
						this.oyi--;
					}
					else
					{
						this.ox += this.dx;
						this.oxi++;
					}
					this.last_frame_time = Time.timeSinceLevelLoad;
					this.SetFrameToMaterial();
				}
			}
			else
			{
				this.started = false;
				if (this.destroy_)
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}
				if (this.destroy_root)
				{
					UnityEngine.Object.Destroy(base.gameObject.transform.root.gameObject);
				}
			}
		}
	}

	private void SetFrameToMaterial()
	{
		this.offset.Set(this.ox, this.oy);
		this.mat.SetTextureOffset("_MainTex", this.offset);
	}

	public void StartAnimation()
	{
		this.start_time = Time.timeSinceLevelLoad;
		this.started = true;
	}

	private Transform cam_transform;

	private Transform myTransform;

	private Material mat;

	public float FPS = 10f;

	private bool started;

	public bool destroy_;

	public bool destroy_root;

	public float Xframes;

	public float Yframes;

	private float dx;

	private float dy;

	private float ox;

	private float oy;

	private int oxi;

	private int oyi;

	private int oxi_max;

	private int oyi_max;

	private float start_time;

	private float frame_length;

	private float last_frame_time;

	private int frame;

	private int max_frame;

	private Vector2 offset;
}
