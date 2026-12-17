using System;
using UnityEngine;

public class Draggable : MonoBehaviour
{
	private void Awake()
	{
		this.ty = this.thumb.position.y;
		UnityEngine.Debug.Log("awake. ty=" + this.thumb.position.y);
	}

	private void Start()
	{
		this.ty = this.thumb.position.y;
		UnityEngine.Debug.Log("start. ty=" + this.thumb.position.y);
	}

	private void FixedUpdate()
	{
		if (Input.GetMouseButton(0))
		{
			Vector3 vector = this.nguiCam.ScreenToWorldPoint(UnityEngine.Input.mousePosition);
			if (GetComponent<Collider>().bounds.min.x < vector.x && GetComponent<Collider>().bounds.max.x > vector.x && GetComponent<Collider>().bounds.min.y < vector.y && GetComponent<Collider>().bounds.max.y > vector.y)
			{
				vector = GetComponent<Collider>().ClosestPointOnBounds(vector);
				this.SetThumbPosition(vector);
				this.sb.color.h = (Vector3.one - (this.thumb.position - GetComponent<Collider>().bounds.min) / GetComponent<Collider>().bounds.size.x).x;
				this.sb.UpdateColor();
			}
		}
	}

	private void SetDragPoint(Vector3 point)
	{
		point = (Vector3.one - point) * GetComponent<Collider>().bounds.size.x + GetComponent<Collider>().bounds.min;
		this.SetThumbPosition(point);
	}

	private void SetThumbPosition(Vector3 point)
	{
		this.thumb.position = new Vector3((!this.fixX) ? point.x : this.thumb.position.x, this.hidden.position.y, this.thumb.position.z);
	}

	public void SetHue(float h)
	{
		this.thumb.position = new Vector3((1f - h) * GetComponent<Collider>().bounds.size.x + GetComponent<Collider>().bounds.min.x, this.hidden.position.y, this.thumb.position.z);
	}

	public bool fixX;

	public bool fixY;

	public Transform thumb;

	private bool dragging;

	public Camera nguiCam;

	public ColorSaturationBrightnessPicker sb;

	public Transform hidden;

	private float ty;
}
