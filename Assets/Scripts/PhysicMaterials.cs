using System;
using UnityEngine;

public class PhysicMaterials : MonoBehaviour
{
	public PhysicMaterial track;

	public float trackGrip = 1f;

	public float trackRollingFriction = 0.018f;

	public float trackStaticFriction = 1f;

	public PhysicMaterial grass;

	public float grassGrip = 0.6f;

	public float grassRollingFriction = 0.05f;

	public float grassStaticFriction = 0.6f;

	public PhysicMaterial sand;

	public float sandGrip = 0.6f;

	public float sandRollingFriction = 0.15f;

	public float sandStaticFriction = 0.8f;

	public PhysicMaterial offRoad;

	public float offRoadGrip = 0.6f;

	public float offRoadRollingFriction = 0.05f;

	public float offRoadStaticFriction = 0.9f;

	public PhysicMaterial DirtTrack;

	public float dirtTrackGrip = 0.7f;

	public float dirtTrackRollingFriction = 0.05f;

	public float dirtTrackStaticFriction = 0.9f;
}
