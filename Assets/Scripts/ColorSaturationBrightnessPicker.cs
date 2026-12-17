using System;
using UnityEngine;

public class ColorSaturationBrightnessPicker : MonoBehaviour
{
	private void Start()
	{
		this.g = (garage)GameObject.Find("garage").GetComponent(typeof(garage));
	}

	public void GetColor()
	{
		if (!this.g)
		{
			this.g = (garage)GameObject.Find("garage").GetComponent(typeof(garage));
		}
		if (this.g.car.GetComponent(typeof(BodyColors)))
		{
			BodyColors bodyColors = (BodyColors)this.g.car.GetComponent(typeof(BodyColors));
			this.color = HSBColor.FromColor(bodyColors.GetShaderParameter());
		}
		this.draggable.SetHue(this.color.h);
		this.UpdateColor();
	}

	public void UpdateColor()
	{
		Material material = this.backgroundMaterial;
		string propertyName = "_Color";
		HSBColor hsbcolor = new HSBColor(this.color.h, 1f, 1f);
		material.SetColor(propertyName, hsbcolor.ToColor());
		garage garage = (garage)GameObject.Find("garage").GetComponent(typeof(garage));
		if (garage.Decal_panel_opened)
		{
			if (garage.car.GetComponent(typeof(CarDecals)))
			{
				CarDecals carDecals = (CarDecals)garage.car.GetComponent(typeof(CarDecals));
				if (garage.decal_color == "decalColor1")
				{
					carDecals.SaveColorProperty(garage.decal_place, "HighlightColor1", this.color.ToColor());
				}
				if (garage.decal_color == "decalColor2")
				{
					carDecals.SaveColorProperty(garage.decal_place, "HighlightColor2", this.color.ToColor());
				}
				this.square.position = new Vector3(GetComponent<Collider>().bounds.size.x * this.color.s + GetComponent<Collider>().bounds.min.x, GetComponent<Collider>().bounds.size.y * this.color.b + GetComponent<Collider>().bounds.min.y, this.square.position.z);
				garage.ShowDecalColors();
			}
		}
		else if (garage.car.GetComponent(typeof(BodyColors)))
		{
			BodyColors bodyColors = (BodyColors)garage.car.GetComponent(typeof(BodyColors));
			bodyColors.SetShaderParameter(this.color.ToColor());
			bodyColors.SaveCarColor();
			bodyColors.UpdateCarColor();
			this.square.position = new Vector3(GetComponent<Collider>().bounds.size.x * this.color.s + GetComponent<Collider>().bounds.min.x, GetComponent<Collider>().bounds.size.y * this.color.b + GetComponent<Collider>().bounds.min.y, this.square.position.z);
		}
	}

	public void SetHue(float h)
	{
		this.color.h = h;
	}

	public void Set(Vector3 point)
	{
		this.color.s = point.x;
		this.color.b = point.y;
		this.UpdateColor();
	}

	private void FixedUpdate()
	{
		if (Input.GetMouseButton(0))
		{
			Vector3 vector = this.nguiCam.ScreenToWorldPoint(UnityEngine.Input.mousePosition);
			if (GetComponent<Collider>().bounds.min.x < vector.x && GetComponent<Collider>().bounds.max.x > vector.x && GetComponent<Collider>().bounds.min.y < vector.y && GetComponent<Collider>().bounds.max.y > vector.y)
			{
				vector = GetComponent<Collider>().ClosestPointOnBounds(vector);
				this.color.s = ((vector - GetComponent<Collider>().bounds.min) / GetComponent<Collider>().bounds.size.x).x;
				this.color.b = ((vector - GetComponent<Collider>().bounds.min) / GetComponent<Collider>().bounds.size.y).y;
				this.UpdateColor();
			}
		}
	}

	public void GetDecalColor1()
	{
		if (!this.g)
		{
			this.g = (garage)GameObject.Find("garage").GetComponent(typeof(garage));
		}
		if (this.g.car.GetComponent(typeof(BodyColors)))
		{
			CarDecals carDecals = (CarDecals)this.g.car.GetComponent(typeof(CarDecals));
			this.color = HSBColor.FromColor(carDecals.GetColor1(this.g.decal_place));
		}
		this.draggable.SetHue(this.color.h);
		this.UpdateColor();
	}

	public void GetDecalColor2()
	{
		if (!this.g)
		{
			this.g = (garage)GameObject.Find("garage").GetComponent(typeof(garage));
		}
		if (this.g.car.GetComponent(typeof(BodyColors)))
		{
			CarDecals carDecals = (CarDecals)this.g.car.GetComponent(typeof(CarDecals));
			this.color = HSBColor.FromColor(carDecals.GetColor2(this.g.decal_place));
		}
		this.draggable.SetHue(this.color.h);
		this.UpdateColor();
	}

	public Material backgroundMaterial;

	public HSBColor color;

	private bool dragging;

	public Camera nguiCam;

	public int activeColor = 1;

	public Draggable draggable;

	private garage g;

	public Transform square;
}
