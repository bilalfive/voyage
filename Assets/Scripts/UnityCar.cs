using System;
using UnityEngine;

[ExecuteInEditMode]
public static class UnityCar
{
	public static GameObject CreateNewCar()
	{
		GameObject gameObject = new GameObject("UnityCar");
		if (gameObject.GetComponent<Rigidbody>() == null)
		{
			UnityCar.mrigidbody = gameObject.AddComponent<Rigidbody>();
			UnityCar.mrigidbody.mass = 1000f;
			UnityCar.mrigidbody.angularDrag = 0f;
			UnityCar.mrigidbody.interpolation = RigidbodyInterpolation.Interpolate;
		}
		else
		{
			UnityCar.mrigidbody = gameObject.GetComponent<Rigidbody>();
		}
		if (gameObject.GetComponent<CarDynamics>() == null)
		{
			UnityCar.carDynamics = gameObject.AddComponent<CarDynamics>();
		}
		else
		{
			UnityCar.carDynamics = gameObject.GetComponent<CarDynamics>();
		}
		UnityCar.centerOfMassObject = new GameObject("COG");
		UnityCar.centerOfMassObject.transform.parent = gameObject.transform;
		UnityCar.centerOfMassObject.transform.localPosition = Vector3.zero;
		UnityCar.centerOfMassObject.transform.localRotation = Quaternion.identity;
		UnityCar.carDynamics.centerOfMass = UnityCar.centerOfMassObject.transform;
		if (gameObject.GetComponent<Drivetrain>() == null)
		{
			UnityCar.drivetrain = gameObject.AddComponent<Drivetrain>();
		}
		else
		{
			UnityCar.drivetrain = gameObject.GetComponent<Drivetrain>();
		}
		if (gameObject.GetComponent<AxisCarController>() == null)
		{
			UnityCar.axisCarController = gameObject.AddComponent<AxisCarController>();
		}
		else
		{
			UnityCar.axisCarController = gameObject.GetComponent<AxisCarController>();
		}
		if (gameObject.GetComponent<Axles>() == null)
		{
			UnityCar.axles = gameObject.AddComponent<Axles>();
		}
		else
		{
			UnityCar.axles = gameObject.GetComponent<Axles>();
		}
		gameObject.layer = 1;
		if (gameObject.transform.Find("Body") == null)
		{
			UnityCar.bodyDown = GameObject.CreatePrimitive(PrimitiveType.Cube);
			UnityCar.bodyDown.name = "Body";
			UnityEngine.Object.DestroyImmediate(UnityCar.bodyDown.GetComponent<Collider>());
			UnityCar.bodyDown.transform.parent = gameObject.transform;
			UnityCar.bodyDown.transform.localPosition = Vector3.zero;
			UnityCar.bodyDown.transform.localRotation = Quaternion.identity;
			UnityCar.bodyDown.transform.localScale = new Vector3(1.5f, 0.5f, 4f);
			UnityCar.bodyUp = GameObject.CreatePrimitive(PrimitiveType.Cube);
			UnityCar.bodyUp.name = "Body";
			UnityEngine.Object.DestroyImmediate(UnityCar.bodyUp.GetComponent<Collider>());
			UnityCar.bodyUp.transform.parent = gameObject.transform;
			UnityCar.bodyUp.transform.localRotation = Quaternion.identity;
			UnityCar.bodyUp.transform.localScale = new Vector3(UnityCar.bodyDown.transform.localScale.x, UnityCar.bodyDown.transform.localScale.y * 0.666f, UnityCar.bodyDown.transform.localScale.z / 2f);
			UnityCar.bodyUp.transform.localPosition = new Vector3(0f, UnityCar.bodyDown.transform.localScale.y - (UnityCar.bodyDown.transform.localScale.y - UnityCar.bodyUp.transform.localScale.y) / 2f, 0f);
		}
		else
		{
			UnityCar.bodyDown = gameObject.transform.Find("Body").gameObject;
		}
		if (gameObject.transform.Find("Collider") == null)
		{
			UnityCar.mcollider = new GameObject("ColliderDown");
			UnityCar.mcollider.transform.parent = gameObject.transform;
			UnityCar.mcollider.transform.localPosition = Vector3.zero;
			UnityCar.mcollider.transform.localRotation = Quaternion.identity;
			UnityCar.boxColliderDown = UnityCar.mcollider.gameObject.AddComponent<BoxCollider>();
			UnityCar.boxColliderDown.transform.localScale = new Vector3(1.5f, 0.5f, 4f);
			UnityCar.mcollider = new GameObject("ColliderUp");
			UnityCar.mcollider.transform.parent = gameObject.transform;
			UnityCar.mcollider.transform.localRotation = Quaternion.identity;
			UnityCar.boxColliderUp = UnityCar.mcollider.gameObject.AddComponent<BoxCollider>();
			UnityCar.boxColliderUp.transform.localScale = new Vector3(UnityCar.boxColliderDown.transform.localScale.x, UnityCar.boxColliderDown.transform.localScale.y * 0.666f, UnityCar.boxColliderDown.transform.localScale.z / 2f);
			UnityCar.boxColliderUp.transform.localPosition = new Vector3(0f, UnityCar.boxColliderDown.transform.localScale.y - (UnityCar.boxColliderDown.transform.localScale.y - UnityCar.boxColliderUp.transform.localScale.y) / 2f, 0f);
		}
		else
		{
			UnityCar.mcollider = gameObject.transform.Find("Collider").gameObject;
			UnityCar.boxColliderDown = UnityCar.mcollider.gameObject.GetComponent<BoxCollider>();
		}
		if (gameObject.transform.Find("wheelFL") == null)
		{
			UnityCar.wheelFL = new GameObject("wheelFL");
			UnityCar.wheelFL.transform.parent = gameObject.transform;
			UnityCar.wheel = UnityCar.wheelFL.gameObject.AddComponent<Wheel>();
			UnityCar.wheelFL.transform.localPosition = new Vector3(-UnityCar.boxColliderDown.transform.localScale.x / 2f + UnityCar.wheel.width / 2f, -0.1f, UnityCar.boxColliderDown.transform.localScale.z / 2f - UnityCar.boxColliderDown.transform.localScale.z / 8f);
			UnityCar.wheelFL.transform.localRotation = Quaternion.identity;
			UnityCar.wheel.showForces = false;
			UnityCar.wheel.wheelPos = WheelPos.FRONT_LEFT;
			UnityCar.axles.frontAxle.leftWheel = UnityCar.wheel;
			UnityCar.model = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			UnityCar.model.name = "modelFL";
			UnityEngine.Object.DestroyImmediate(UnityCar.model.GetComponent<Collider>());
			UnityCar.model.transform.parent = UnityCar.wheelFL.transform;
			UnityCar.model.transform.localPosition = Vector3.zero;
			UnityCar.model.transform.localRotation = Quaternion.identity;
			UnityCar.model.transform.localScale = new Vector3(UnityCar.wheel.width, UnityCar.wheel.radius * 2f, UnityCar.wheel.radius * 2f);
			UnityCar.wheel.model = UnityCar.model;
		}
		else
		{
			UnityCar.wheelFL = gameObject.transform.Find("wheelFL").gameObject;
		}
		if (LayerMask.NameToLayer("Wheel") != -1)
		{
			UnityCar.wheelFL.gameObject.layer = LayerMask.NameToLayer("Wheel");
		}
		if (gameObject.transform.Find("wheelFR") == null)
		{
			UnityCar.wheelFR = new GameObject("wheelFR");
			UnityCar.wheelFR.transform.parent = gameObject.transform;
			UnityCar.wheel = UnityCar.wheelFR.gameObject.AddComponent<Wheel>();
			UnityCar.wheelFR.transform.localPosition = new Vector3(UnityCar.boxColliderDown.transform.localScale.x / 2f - UnityCar.wheel.width / 2f, -0.1f, UnityCar.boxColliderDown.transform.localScale.z / 2f - UnityCar.boxColliderDown.transform.localScale.z / 8f);
			UnityCar.wheelFR.transform.localRotation = Quaternion.identity;
			UnityCar.wheel.showForces = false;
			UnityCar.wheel.wheelPos = WheelPos.FRONT_RIGHT;
			UnityCar.axles.frontAxle.rightWheel = UnityCar.wheel;
			UnityCar.model = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			UnityCar.model.name = "modelFR";
			UnityEngine.Object.DestroyImmediate(UnityCar.model.GetComponent<Collider>());
			UnityCar.model.transform.parent = UnityCar.wheelFR.transform;
			UnityCar.model.transform.localPosition = Vector3.zero;
			UnityCar.model.transform.localRotation = Quaternion.identity;
			UnityCar.model.transform.localScale = new Vector3(UnityCar.wheel.width, UnityCar.wheel.radius * 2f, UnityCar.wheel.radius * 2f);
			UnityCar.wheel.model = UnityCar.model;
		}
		else
		{
			UnityCar.wheelFR = gameObject.transform.Find("wheelFR").gameObject;
		}
		if (LayerMask.NameToLayer("Wheel") != -1)
		{
			UnityCar.wheelFR.gameObject.layer = LayerMask.NameToLayer("Wheel");
		}
		if (gameObject.transform.Find("wheelRL") == null)
		{
			UnityCar.wheelRL = new GameObject("wheelRL");
			UnityCar.wheelRL.transform.parent = gameObject.transform;
			UnityCar.wheel = UnityCar.wheelRL.gameObject.AddComponent<Wheel>();
			UnityCar.wheelRL.transform.localPosition = new Vector3(-UnityCar.boxColliderDown.transform.localScale.x / 2f + UnityCar.wheel.width / 2f, -0.1f, -(UnityCar.boxColliderDown.transform.localScale.z / 2f - UnityCar.boxColliderDown.transform.localScale.z / 8f));
			UnityCar.wheelRL.transform.localRotation = Quaternion.identity;
			UnityCar.wheel.showForces = false;
			UnityCar.wheel.wheelPos = WheelPos.REAR_LEFT;
			UnityCar.axles.rearAxle.leftWheel = UnityCar.wheel;
			UnityCar.model = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			UnityCar.model.name = "modelRL";
			UnityEngine.Object.DestroyImmediate(UnityCar.model.GetComponent<Collider>());
			UnityCar.model.transform.parent = UnityCar.wheelRL.transform;
			UnityCar.model.transform.localPosition = Vector3.zero;
			UnityCar.model.transform.localRotation = Quaternion.identity;
			UnityCar.model.transform.localScale = new Vector3(UnityCar.wheel.width, UnityCar.wheel.radius * 2f, UnityCar.wheel.radius * 2f);
			UnityCar.wheel.model = UnityCar.model;
		}
		else
		{
			UnityCar.wheelRL = gameObject.transform.Find("wheelRL").gameObject;
		}
		if (LayerMask.NameToLayer("Wheel") != -1)
		{
			UnityCar.wheelRL.gameObject.layer = LayerMask.NameToLayer("Wheel");
		}
		if (gameObject.transform.Find("wheelRR") == null)
		{
			UnityCar.wheelRR = new GameObject("wheelRR");
			UnityCar.wheelRR.transform.parent = gameObject.transform;
			UnityCar.wheel = UnityCar.wheelRR.gameObject.AddComponent<Wheel>();
			UnityCar.wheelRR.transform.localPosition = new Vector3(UnityCar.boxColliderDown.transform.localScale.x / 2f - UnityCar.wheel.width / 2f, -0.1f, -(UnityCar.boxColliderDown.transform.localScale.z / 2f - UnityCar.boxColliderDown.transform.localScale.z / 8f));
			UnityCar.wheelRR.transform.localRotation = Quaternion.identity;
			UnityCar.wheel.showForces = false;
			UnityCar.wheel.wheelPos = WheelPos.REAR_RIGHT;
			UnityCar.axles.rearAxle.rightWheel = UnityCar.wheel;
			UnityCar.model = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			UnityCar.model.name = "modelRR";
			UnityEngine.Object.DestroyImmediate(UnityCar.model.GetComponent<Collider>());
			UnityCar.model.transform.parent = UnityCar.wheelRR.transform;
			UnityCar.model.transform.localPosition = Vector3.zero;
			UnityCar.model.transform.localRotation = Quaternion.identity;
			UnityCar.model.transform.localScale = new Vector3(UnityCar.wheel.width, UnityCar.wheel.radius * 2f, UnityCar.wheel.radius * 2f);
			UnityCar.wheel.model = UnityCar.model;
		}
		else
		{
			UnityCar.wheelRR = gameObject.transform.Find("wheelRR").gameObject;
		}
		if (LayerMask.NameToLayer("Wheel") != -1)
		{
			UnityCar.wheelRR.gameObject.layer = LayerMask.NameToLayer("Wheel");
		}
		UnityCar.axles.frontAxle.maxSteeringAngle = 33f;
		UnityCar.axles.frontAxle.handbrakeFrictionTorque = 0f;
		UnityCar.axles.rearAxle.maxSteeringAngle = 0f;
		UnityCar.axles.rearAxle.handbrakeFrictionTorque = 1000f;
		UnityCar.axles.frontAxle.tires = CarDynamics.Tires.competition_front;
		UnityCar.axles.rearAxle.tires = CarDynamics.Tires.competition_rear;
		UnityCar.axles.SetWheels();
		UnityCar.drivetrain.enabled = true;
		UnityCar.axisCarController.enabled = true;
		return gameObject;
	}

	private static Drivetrain drivetrain;

	private static AxisCarController axisCarController;

	private static CarDynamics carDynamics;

	private static SoundController soundController;

	private static Rigidbody mrigidbody;

	private static Axles axles;

	private static Wheel wheel;

	private static GameObject wheelFL;

	private static GameObject wheelFR;

	private static GameObject wheelRL;

	private static GameObject wheelRR;

	private static GameObject model;

	private static BoxCollider boxColliderDown;

	private static BoxCollider boxColliderUp;

	private static GameObject bodyDown;

	private static GameObject bodyUp;

	private static GameObject mcollider;

	private static GameObject dashBoard;

	private static GameObject centerOfMassObject;
}
