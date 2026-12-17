using System;
using UnityEngine;

[Serializable]
public class LimitedFloat
{
	public LimitedFloat(float argStartValue)
	{
		this.current = argStartValue;
		this.min = float.MinValue;
		this.max = float.MaxValue;
	}

	public LimitedFloat(float argStartValue, float argMin, float argMax)
	{
		this.current = argStartValue;
		this.min = argMin;
		this.max = argMax;
	}

	public LimitedFloat(LimitedFloat argCopy)
	{
		this.min = argCopy.Min;
		this.max = argCopy.Max;
		this.current = argCopy.Current;
	}

	public float Min
	{
		get
		{
			return this.min;
		}
		set
		{
			this.min = value;
		}
	}

	public float Max
	{
		get
		{
			return this.max;
		}
		set
		{
			this.max = Mathf.Clamp(value, this.min, float.MaxValue);
		}
	}

	public float Current
	{
		get
		{
			return this.current;
		}
		set
		{
			this.current = Mathf.Clamp(value, this.min, this.max);
		}
	}

	public static LimitedFloat operator +(LimitedFloat argLHS, float argRHS)
	{
		LimitedFloat limitedFloat = new LimitedFloat(argLHS);
		limitedFloat.Current += argRHS;
		return limitedFloat;
	}

	public static LimitedFloat operator -(LimitedFloat argLHS, float argRHS)
	{
		LimitedFloat limitedFloat = new LimitedFloat(argLHS);
		limitedFloat.Current -= argRHS;
		return limitedFloat;
	}

	[SerializeField]
	private float min;

	[SerializeField]
	private float max;

	[SerializeField]
	private float current;
}
