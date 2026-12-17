using System;
using UnityEngine;

public class ExiCarNumber : MonoBehaviour
{
	private void Awake()
	{
		CarNumbers carNumbers = (CarNumbers)GameObject.Find("CarNumbers").GetComponent(typeof(CarNumbers));
		this.tc = (ExiTrafficCar)base.gameObject.GetComponent(typeof(ExiTrafficCar));
		Material[] materials = this.number1.GetComponent<Renderer>().materials;
		Material[] materials2 = this.number2.GetComponent<Renderer>().materials;
		switch (this.style)
		{
		case ExiCarNumber.CarNumberStyle.cnsProstoi:
			materials[1] = carNumbers.numbers[UnityEngine.Random.Range(0, carNumbers.numbers.Length - 1)];
			materials[0] = carNumbers.regions[UnityEngine.Random.Range(0, carNumbers.regions.Length - 1)];
			materials2[1] = carNumbers.numbers[UnityEngine.Random.Range(0, carNumbers.numbers.Length - 1)];
			materials2[0] = carNumbers.regions[UnityEngine.Random.Range(0, carNumbers.regions.Length - 1)];
			break;
		case ExiCarNumber.CarNumberStyle.cnsBlatnoy:
			materials[1] = carNumbers.cool_numbers[UnityEngine.Random.Range(0, carNumbers.cool_numbers.Length - 1)];
			materials[0] = carNumbers.regions[UnityEngine.Random.Range(0, carNumbers.regions.Length - 1)];
			materials2[1] = carNumbers.cool_numbers[UnityEngine.Random.Range(0, carNumbers.cool_numbers.Length - 1)];
			materials2[0] = carNumbers.regions[UnityEngine.Random.Range(0, carNumbers.regions.Length - 1)];
			break;
		case ExiCarNumber.CarNumberStyle.cnsPravitelstvo:
			materials[1] = carNumbers.cool_numbers[UnityEngine.Random.Range(0, carNumbers.cool_numbers.Length - 1)];
			materials[0] = carNumbers.cool_regions[UnityEngine.Random.Range(0, carNumbers.cool_regions.Length - 1)];
			materials2[1] = carNumbers.cool_numbers[UnityEngine.Random.Range(0, carNumbers.cool_numbers.Length - 1)];
			materials2[0] = carNumbers.cool_regions[UnityEngine.Random.Range(0, carNumbers.cool_regions.Length - 1)];
			break;
		}
		this.number1.GetComponent<Renderer>().materials = materials;
		this.number2.GetComponent<Renderer>().materials = materials2;
	}

	private void Update()
	{
		this.number1.GetComponent<Renderer>().enabled = (this.tc.pcar_distance < 200f);
		this.number2.GetComponent<Renderer>().enabled = (this.tc.pcar_distance < 200f);
	}

	public ExiCarNumber.CarNumberStyle style;

	public GameObject number1;

	public GameObject number2;

	private ExiTrafficCar tc;

	public enum CarNumberStyle
	{
		cnsProstoi,
		cnsBlatnoy,
		cnsPravitelstvo
	}
}
