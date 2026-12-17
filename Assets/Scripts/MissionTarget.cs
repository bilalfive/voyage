using System;

[Serializable]
public class MissionTarget
{
	public MissionTarget.fmTarget missionTarget;

	public float valueTime;

	public float valueSpeed;

	public enum fmTarget
	{
		fmTime,
		fmSpeed,
		fmMaxSpeedOnWay
	}
}
