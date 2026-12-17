using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WMG_Pie_Graph : WMG_GUI_Functions
{
	private void Start()
	{
		if (this.graphManager != null)
		{
			this.setManager(this.graphManager);
		}
	}

	private void Update()
	{
		if (this.updateGraph && !this.updateGraphEveryFrame && !this.isAnimating && !this.isSortAnimating)
		{
			this.updateGraph = false;
			this.refreshGraph(this.animationDuration);
		}
		if (this.updateGraphEveryFrame)
		{
			this.updateGraph = false;
			this.animationDuration = 0f;
			this.sortAnimationDuration = 0f;
			this.refreshGraph(0f);
		}
	}

	public void setManager(GameObject managerObject)
	{
		this.graphManager = managerObject;
		this.theGraph = managerObject.GetComponent<WMG_Graph_Manager>();
	}

	public void refreshGraph(float animateDuration)
	{
		bool flag = false;
		this.numSlices = this.sliceValues.Count;
		if (this.limitNumberSlices && this.numSlices > this.maxNumberSlices)
		{
			this.numSlices = this.maxNumberSlices;
			if (this.includeOthers)
			{
				flag = true;
				this.numSlices++;
			}
		}
		for (int i = 0; i < this.numSlices; i++)
		{
			if (this.sliceLabels.Count <= i)
			{
				this.sliceLabels.Add(string.Empty);
			}
			if (this.sliceColors.Count <= i)
			{
				this.sliceColors.Add(Color.white);
			}
			if (this.slices.Count <= i)
			{
				GameObject item = this.theGraph.CreateNode(this.nodePrefab, this.slicesParent);
				this.slices.Add(item);
			}
			if (this.sliceLegendEntries.Count <= i)
			{
				GameObject item2 = this.theGraph.CreateNode(this.legendEntryPrefab, this.legendParent);
				this.sliceLegendEntries.Add(item2);
			}
			if (this.slicePercents.Count <= i)
			{
				this.slicePercents.Add(0f);
			}
			if (this.sliceExplodeAngles.Count <= i)
			{
				this.sliceExplodeAngles.Add(0f);
			}
		}
		float num = 0f;
		float num2 = 0f;
		for (int j = 0; j < this.sliceValues.Count; j++)
		{
			num2 += this.sliceValues[j];
			if (flag && j >= this.maxNumberSlices)
			{
				num += this.sliceValues[j];
			}
			if (this.limitNumberSlices && !flag && j >= this.maxNumberSlices)
			{
				num2 -= this.sliceValues[j];
			}
		}
		for (int k = this.sliceLegendEntries.Count - 1; k >= 0; k--)
		{
			if (this.sliceLegendEntries[k] != null && k >= this.numSlices)
			{
				WMG_Node component = this.sliceLegendEntries[k].GetComponent<WMG_Node>();
				this.theGraph.DeleteNode(component);
				this.sliceLegendEntries.RemoveAt(k);
			}
		}
		for (int l = this.slices.Count - 1; l >= 0; l--)
		{
			if (this.slices[l] != null && l >= this.numSlices)
			{
				WMG_Node component2 = this.slices[l].GetComponent<WMG_Node>();
				this.theGraph.DeleteNode(component2);
				this.slices.RemoveAt(l);
			}
		}
		if (this.legendType != WMG_Pie_Graph.labelTypes.None && !this.theGraph.activeInHierarchy(this.legendParent))
		{
			this.theGraph.SetActive(this.legendParent, true);
		}
		if (this.legendType == WMG_Pie_Graph.labelTypes.None && this.theGraph.activeInHierarchy(this.legendParent))
		{
			this.theGraph.SetActive(this.legendParent, false);
		}
		base.changeSpriteWidth(this.legendBackground, Mathf.RoundToInt(this.legendWidth));
		base.changeSpriteHeight(this.legendBackground, Mathf.RoundToInt(10f + this.legendRowHeight * (float)this.numSlices));
		WMG_Node component3 = this.slices[0].GetComponent<WMG_Node>();
		if (this.legendLocation == WMG_Pie_Graph.legendLocations.Right)
		{
			this.legendParent.transform.localPosition = new Vector3(base.getSpriteWidth(this.legendBackground) / 2f + base.getSpriteWidth(component3.objectToColor) / 2f + 20f, 0f, this.legendParent.transform.localPosition.z);
		}
		else if (this.legendLocation == WMG_Pie_Graph.legendLocations.Left)
		{
			this.legendParent.transform.localPosition = new Vector3(-base.getSpriteWidth(this.legendBackground) / 2f - base.getSpriteWidth(component3.objectToColor) / 2f - 20f, 0f, this.legendParent.transform.localPosition.z);
		}
		else if (this.legendLocation == WMG_Pie_Graph.legendLocations.Below)
		{
			this.legendParent.transform.localPosition = new Vector3(0f, -base.getSpriteHeight(this.legendBackground) / 2f - base.getSpriteHeight(component3.objectToColor) / 2f - 20f, this.legendParent.transform.localPosition.z);
		}
		float num3 = 0f;
		for (int m = 0; m < this.numSlices; m++)
		{
			this.sliceLegendEntries[m].transform.localPosition = new Vector3(-base.getSpriteWidth(this.legendBackground) / 2f + 30f, base.getSpriteHeight(this.legendBackground) / 2f - 25f - (float)(m * 40), 0f);
			WMG_Node component4 = this.sliceLegendEntries[m].GetComponent<WMG_Node>();
			UISprite component5 = component4.objectToColor.GetComponent<UISprite>();
			float numberToMult = Mathf.Pow(10f, (float)(this.numberDecimalsInPercents + 2));
			float num4 = -1f * num3;
			if (num4 < 0f)
			{
				num4 += 360f;
			}
			WMG_Node component6 = this.slices[m].GetComponent<WMG_Node>();
			if (this.sliceLabelType != WMG_Pie_Graph.labelTypes.None && !this.theGraph.activeInHierarchy(component6.objectToLabel))
			{
				this.theGraph.SetActive(component6.objectToLabel, true);
			}
			if (this.sliceLabelType == WMG_Pie_Graph.labelTypes.None && this.theGraph.activeInHierarchy(component6.objectToLabel))
			{
				this.theGraph.SetActive(component6.objectToLabel, false);
			}
			float num5 = this.sliceValues[m] / num2;
			if (flag && m == this.numSlices - 1)
			{
				num5 = num / num2;
				base.StartCoroutine(this.AnimateSpriteFill(m, animateDuration, num5, num4, this.numSlices - 1, this.includeOthersColor));
				this.setLabelData(component4.objectToLabel, this.legendType, this.includeOthersLabel, num5, num, numberToMult);
				this.setLabelData(component6.objectToLabel, this.sliceLabelType, this.includeOthersLabel, num5, num, numberToMult);
				component5.color = this.includeOthersColor;
			}
			else
			{
				base.StartCoroutine(this.AnimateSpriteFill(m, animateDuration, num5, num4, this.numSlices - 1, this.sliceColors[m]));
				this.setLabelData(component4.objectToLabel, this.legendType, this.sliceLabels[m], num5, this.sliceValues[m], numberToMult);
				this.setLabelData(component6.objectToLabel, this.sliceLabelType, this.sliceLabels[m], num5, this.sliceValues[m], numberToMult);
				component5.color = this.sliceColors[m];
			}
			num3 += num5 * 360f;
		}
	}

	private IEnumerator AnimateSpriteFill(int sliceNum, float animateDuration, float afterFill, float newAngle, int lastSliceNum, Color newSliceColor)
	{
		if (sliceNum == 0)
		{
			this.isAnimating = true;
		}
		WMG_Node pieSlice = this.slices[sliceNum].GetComponent<WMG_Node>();
		UISprite sliceSprite = pieSlice.objectToColor.GetComponent<UISprite>();
		float t = 0f;
		float beforeFill = this.slicePercents[sliceNum];
		float beforeRot = sliceSprite.transform.localEulerAngles.z;
		float fill = beforeFill;
		float rot = beforeRot;
		float beforeExplodeAngle = beforeRot * -1f + 0.5f * beforeFill * 360f;
		float afterExplodeAngle = newAngle * -1f + 0.5f * afterFill * 360f;
		float explodeFromAngle = beforeExplodeAngle;
		sliceSprite.color = newSliceColor;
		while (t < animateDuration)
		{
			float animationPercent = t / animateDuration;
			fill = Mathf.Lerp(beforeFill, afterFill, animationPercent);
			rot = Mathf.Lerp(beforeRot, newAngle, animationPercent);
			explodeFromAngle = Mathf.Lerp(beforeExplodeAngle, afterExplodeAngle, animationPercent);
			t += Time.deltaTime;
			sliceSprite.fillAmount = fill;
			sliceSprite.transform.localEulerAngles = new Vector3(0f, 0f, rot);
			this.slices[sliceNum].transform.localPosition = new Vector3(this.explodeLength * Mathf.Sin(explodeFromAngle * 0.0174532924f), this.explodeLength * Mathf.Cos(explodeFromAngle * 0.0174532924f), this.slices[sliceNum].transform.localPosition.z);
			pieSlice.objectToLabel.transform.localPosition = new Vector3((this.explodeLength + this.sliceLabelExplodeLength + base.getSpriteWidth(pieSlice.objectToColor) / 4f) * Mathf.Sin(explodeFromAngle * 0.0174532924f), (this.explodeLength + this.sliceLabelExplodeLength + base.getSpriteHeight(pieSlice.objectToColor) / 4f) * Mathf.Cos(explodeFromAngle * 0.0174532924f), pieSlice.objectToLabel.transform.localPosition.z);
			yield return null;
		}
		this.sliceExplodeAngles[sliceNum] = afterExplodeAngle;
		this.slicePercents[sliceNum] = afterFill;
		this.slices[sliceNum].name = this.sliceLabels[sliceNum];
		this.sliceLegendEntries[sliceNum].name = this.sliceLabels[sliceNum];
		sliceSprite.fillAmount = afterFill;
		sliceSprite.transform.localEulerAngles = new Vector3(0f, 0f, newAngle);
		this.slices[sliceNum].transform.localPosition = new Vector3(this.explodeLength * Mathf.Sin(afterExplodeAngle * 0.0174532924f), this.explodeLength * Mathf.Cos(afterExplodeAngle * 0.0174532924f), this.slices[sliceNum].transform.localPosition.z);
		pieSlice.objectToLabel.transform.localPosition = new Vector3((this.explodeLength + this.sliceLabelExplodeLength + base.getSpriteWidth(pieSlice.objectToColor) / 4f) * Mathf.Sin(afterExplodeAngle * 0.0174532924f), (this.explodeLength + this.sliceLabelExplodeLength + base.getSpriteHeight(pieSlice.objectToColor) / 4f) * Mathf.Cos(afterExplodeAngle * 0.0174532924f), pieSlice.objectToLabel.transform.localPosition.z);
		if (sliceNum == lastSliceNum)
		{
			this.isAnimating = false;
			bool wasASwap = false;
			if (this.sortBy != WMG_Pie_Graph.sortMethod.None)
			{
				wasASwap = this.sortData();
			}
			if (wasASwap)
			{
				this.isSortAnimating = true;
				this.shrinkSlices();
			}
		}
		yield break;
	}

	private void shrinkSlices()
	{
		if (this.sortAnimationDuration == 0f)
		{
			this.isSortAnimating = false;
			this.refreshGraph(0f);
		}
		else
		{
			for (int i = 0; i < this.numSlices; i++)
			{
				if (i == 0)
				{
					TweenScale tweenScale = TweenScale.Begin(this.slices[i], this.sortAnimationDuration / 2f, Vector3.zero);
					tweenScale.eventReceiver = base.gameObject;
					tweenScale.callWhenFinished = "enlargeSlices";
				}
				else
				{
					TweenScale.Begin(this.slices[i], this.sortAnimationDuration / 2f, Vector3.zero);
				}
			}
		}
	}

	private void enlargeSlices()
	{
		this.refreshGraph(0f);
		for (int i = 0; i < this.numSlices; i++)
		{
			if (i == 0)
			{
				TweenScale tweenScale = TweenScale.Begin(this.slices[i], this.sortAnimationDuration / 2f, Vector3.one);
				tweenScale.eventReceiver = base.gameObject;
				tweenScale.callWhenFinished = "endSortAnimating";
			}
			else
			{
				TweenScale.Begin(this.slices[i], this.sortAnimationDuration / 2f, Vector3.one);
			}
		}
	}

	private void endSortAnimating()
	{
		this.isSortAnimating = false;
	}

	private void setLabelData(GameObject theLabel, WMG_Pie_Graph.labelTypes theLabelType, string labelText, float slicePercent, float sliceValue, float numberToMult)
	{
		UILabel component = theLabel.GetComponent<UILabel>();
		string text = labelText;
		if (theLabelType == WMG_Pie_Graph.labelTypes.Labels_Percents)
		{
			text = text + " (" + (Mathf.Round(slicePercent * numberToMult) / numberToMult * 100f).ToString() + "%)";
		}
		else if (theLabelType == WMG_Pie_Graph.labelTypes.Labels_Values)
		{
			text = text + " (" + Mathf.Round(sliceValue).ToString() + ")";
		}
		else if (theLabelType == WMG_Pie_Graph.labelTypes.Labels_Values_Percents)
		{
			string text2 = text;
			text = string.Concat(new string[]
			{
				text2,
				" - ",
				Mathf.Round(sliceValue).ToString(),
				" (",
				(Mathf.Round(slicePercent * numberToMult) / numberToMult * 100f).ToString(),
				"%)"
			});
		}
		else if (theLabelType == WMG_Pie_Graph.labelTypes.Values_Only)
		{
			text = Mathf.Round(sliceValue).ToString();
		}
		else if (theLabelType == WMG_Pie_Graph.labelTypes.Percents_Only)
		{
			text = (Mathf.Round(slicePercent * numberToMult) / numberToMult * 100f).ToString() + "%";
		}
		else if (theLabelType == WMG_Pie_Graph.labelTypes.Values_Percents)
		{
			text = Mathf.Round(sliceValue).ToString() + " (" + (Mathf.Round(slicePercent * numberToMult) / numberToMult * 100f).ToString() + "%)";
		}
		component.text = text;
	}

	private bool sortData()
	{
		bool result = false;
		bool flag = true;
		int num = this.numSlices;
		int num2 = 1;
		while (num2 <= num && flag)
		{
			flag = false;
			for (int i = 0; i < num - 1; i++)
			{
				bool flag2 = false;
				if (this.sortBy == WMG_Pie_Graph.sortMethod.Largest_First)
				{
					if (this.sliceValues[i + 1] > this.sliceValues[i])
					{
						flag2 = true;
					}
				}
				else if (this.sortBy == WMG_Pie_Graph.sortMethod.Smallest_First)
				{
					if (this.sliceValues[i + 1] < this.sliceValues[i])
					{
						flag2 = true;
					}
				}
				else if (this.sortBy == WMG_Pie_Graph.sortMethod.Alphabetically)
				{
					if (this.sliceLabels[i + 1].CompareTo(this.sliceLabels[i]) == -1)
					{
						flag2 = true;
					}
				}
				else if (this.sortBy == WMG_Pie_Graph.sortMethod.Reverse_Alphabetically && this.sliceLabels[i + 1].CompareTo(this.sliceLabels[i]) == 1)
				{
					flag2 = true;
				}
				if (flag2)
				{
					float value = this.sliceValues[i];
					this.sliceValues[i] = this.sliceValues[i + 1];
					this.sliceValues[i + 1] = value;
					string value2 = this.sliceLabels[i];
					this.sliceLabels[i] = this.sliceLabels[i + 1];
					this.sliceLabels[i + 1] = value2;
					value = this.slicePercents[i];
					this.slicePercents[i] = this.slicePercents[i + 1];
					this.slicePercents[i + 1] = value;
					GameObject value3 = this.slices[i];
					this.slices[i] = this.slices[i + 1];
					this.slices[i + 1] = value3;
					if (this.swapColorsDuringSort)
					{
						Color value4 = this.sliceColors[i];
						this.sliceColors[i] = this.sliceColors[i + 1];
						this.sliceColors[i + 1] = value4;
					}
					flag = true;
					result = true;
				}
			}
			num2++;
		}
		return result;
	}

	public bool updateGraph;

	public bool updateGraphEveryFrame;

	public float animationDuration;

	public float sortAnimationDuration;

	public GameObject slicesParent;

	public GameObject legendParent;

	public GameObject legendBackground;

	public UnityEngine.Object legendEntryPrefab;

	public GameObject graphManager;

	public UnityEngine.Object nodePrefab;

	public List<float> sliceValues;

	public List<string> sliceLabels;

	public List<Color> sliceColors;

	public WMG_Pie_Graph.sortMethod sortBy;

	public bool swapColorsDuringSort;

	public float explodeLength;

	public WMG_Pie_Graph.labelTypes legendType;

	public WMG_Pie_Graph.legendLocations legendLocation;

	public float legendWidth;

	public float legendRowHeight;

	public WMG_Pie_Graph.labelTypes sliceLabelType;

	public float sliceLabelExplodeLength;

	public int numberDecimalsInPercents;

	public bool limitNumberSlices;

	public int maxNumberSlices;

	public bool includeOthers;

	public string includeOthersLabel;

	public Color includeOthersColor;

	private int numSlices;

	private bool isAnimating;

	private bool isSortAnimating;

	private List<GameObject> slices = new List<GameObject>();

	private List<float> slicePercents = new List<float>();

	private List<float> sliceExplodeAngles = new List<float>();

	private List<GameObject> sliceLegendEntries = new List<GameObject>();

	private WMG_Graph_Manager theGraph;

	public enum sortMethod
	{
		None,
		Largest_First,
		Smallest_First,
		Alphabetically,
		Reverse_Alphabetically
	}

	public enum labelTypes
	{
		None,
		Labels_Only,
		Labels_Percents,
		Labels_Values,
		Labels_Values_Percents,
		Values_Only,
		Percents_Only,
		Values_Percents
	}

	public enum legendLocations
	{
		Right,
		Left,
		Below
	}
}
