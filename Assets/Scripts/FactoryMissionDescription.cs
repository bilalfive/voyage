using System;

[Serializable]
public class FactoryMissionDescription
{
	public MissionTarget target;

	public string level;

	public string description_en;

	public string description_ru;

	public string sucess_ru;

	public string sucess_en;

	public string failed_ru;

	public string failed_en;

	public string car;

	public float day_time = 11f;
}
