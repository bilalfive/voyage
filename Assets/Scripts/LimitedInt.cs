using System;
using UnityEngine;

[Serializable]
public class LimitedInt
{
	public LimitedInt(int argStartValue)
	{
		this.current = argStartValue;
		this.min = int.MinValue;
		this.max = int.MaxValue;
	}

	public LimitedInt(int argStartValue, int argMin, int argMax)
	{
		this.current = argStartValue;
		this.min = argMin;
		this.max = argMax;
	}

	public LimitedInt(LimitedInt argCopy)
	{
		this.min = argCopy.min;
		this.max = argCopy.max;
		this.current = argCopy.current;
	}

	public int Min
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

	public int Max
	{
		get
		{
			return this.max;
		}
		set
		{
			this.max = Mathf.Clamp(value, this.min, int.MaxValue);
		}
	}

	public int Current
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

	public static LimitedInt operator +(LimitedInt argLHS, int argRHS)
	{
		LimitedInt limitedInt = new LimitedInt(argLHS);
		limitedInt.Current += argRHS;
		return limitedInt;
	}

	public static LimitedInt operator -(LimitedInt argLHS, int argRHS)
	{
		LimitedInt limitedInt = new LimitedInt(argLHS);
		limitedInt.Current -= argRHS;
		return limitedInt;
	}

	[SerializeField]
	private int min;

	[SerializeField]
	private int max;

	[SerializeField]
	private int current;
}
