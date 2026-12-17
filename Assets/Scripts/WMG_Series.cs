using System;
using System.Collections.Generic;
using UnityEngine;

public class WMG_Series : MonoBehaviour
{
	private void Start()
	{
		this.legendEntryParent = this.theGraph.CreateNode(this.legendEntryPrefab, base.gameObject);
		this.legendEntryParent.name = base.name + "-Legend";
		this.legendEntryParent.GetComponent<WMG_Node>().seriesRef = this;
		this.legendEntryParent.transform.parent = this.theGraph.legendParent.transform;
		this.legendEntryNodeLeft = this.theGraph.CreateNode(this.legendEntryEmptyNodePrefab, this.legendEntryParent);
		this.legendEntryNodeRight = this.theGraph.CreateNode(this.legendEntryEmptyNodePrefab, this.legendEntryParent);
		if (this.theGraph.isDaikon())
		{
			this.theGraph.changeSpritePivot(this.legendEntryNodeLeft, WMG_GUI_Functions.WMGpivotTypes.Center);
			this.theGraph.changeSpritePivot(this.legendEntryNodeRight, WMG_GUI_Functions.WMGpivotTypes.Center);
		}
	}

	public GameObject getLegendParent()
	{
		return this.legendEntryParent;
	}

	public List<GameObject> getPoints()
	{
		return this.points;
	}

	public List<GameObject> getLines()
	{
		return this.lines;
	}

	public Vector2 getNodeValue(WMG_Node aNode)
	{
		for (int i = 0; i < this.pointValues.Count; i++)
		{
			if (this.points[i].GetComponent<WMG_Node>() == aNode)
			{
				return this.pointValues[i];
			}
		}
		return Vector2.zero;
	}

	private void setAllChanged()
	{
		this.pointValuesChanged = true;
		this.hideLinesChanged = true;
		this.hidePointsChanged = true;
		this.lineColorChanged = true;
		this.pointColorChanged = true;
		this.lineScaleChanged = true;
		this.pointWidthHeightChanged = true;
		this.legendEntryLinkSpacingChanged = true;
		this.linePaddingChanged = true;
	}

	public void setPointValuesChanged(bool val)
	{
		this.pointValuesChanged = val;
	}

	public bool getPointValuesChanged()
	{
		return this.pointValuesChanged;
	}

	public void checkCache()
	{
		if (this.cachedPointValues.Count != this.pointValues.Count)
		{
			this.cachedPointValues = new List<Vector2>(this.pointValues);
			this.setAllChanged();
		}
		else
		{
			for (int i = 0; i < this.pointValues.Count; i++)
			{
				if (!Mathf.Approximately(this.pointValues[i].x, this.cachedPointValues[i].x) || !Mathf.Approximately(this.pointValues[i].y, this.cachedPointValues[i].y))
				{
					this.cachedPointValues = new List<Vector2>(this.pointValues);
					this.setAllChanged();
					break;
				}
			}
		}
		this.theGraph.updateCacheAndFlagFloat(ref this.cachedXDistBetweenPoints, this.xDistBetweenPoints, ref this.pointValuesChanged);
		this.theGraph.updateCacheAndFlagBool(ref this.cachedUseXDistBetweenToSpace, this.UseXDistBetweenToSpace, ref this.pointValuesChanged);
		this.theGraph.updateCacheAndFlagBool(ref this.cachedAutoUpdateXDistBetween, this.AutoUpdateXDistBetween, ref this.pointValuesChanged);
		if (this.cachedConnectFirstToLast != this.connectFirstToLast)
		{
			this.cachedConnectFirstToLast = this.connectFirstToLast;
			this.setAllChanged();
		}
		this.theGraph.updateCacheAndFlagBool(ref this.cachedHidePoints, this.hidePoints, ref this.hidePointsChanged);
		this.theGraph.updateCacheAndFlagBool(ref this.cachedHideLines, this.hideLines, ref this.hideLinesChanged);
		this.theGraph.updateCacheAndFlagColor(ref this.cachedLineColor, this.lineColor, ref this.lineColorChanged);
		this.theGraph.updateCacheAndFlagColor(ref this.cachedPointColor, this.pointColor, ref this.pointColorChanged);
		this.theGraph.updateCacheAndFlagFloat(ref this.cachedLineScale, this.lineScale, ref this.lineScaleChanged);
		this.theGraph.updateCacheAndFlagFloat(ref this.cachedPointWidthHeight, this.pointWidthHeight, ref this.pointWidthHeightChanged);
		this.theGraph.updateCacheAndFlagInt(ref this.cachedPointPrefab, this.pointPrefab, ref this.prefabChanged);
		this.theGraph.updateCacheAndFlagInt(ref this.cachedLinkPrefab, this.linkPrefab, ref this.prefabChanged);
		if (this.cachedSeriesType != this.theGraph.graphType)
		{
			this.cachedSeriesType = this.theGraph.graphType;
			this.prefabChanged = true;
		}
		if (this.prefabChanged)
		{
			this.setAllChanged();
		}
		this.theGraph.updateCacheAndFlagString(ref this.cachedSeriesName, this.seriesName, ref this.seriesNameChanged);
		this.theGraph.updateCacheAndFlagFloat(ref this.cachedLegendEntryFontSize, this.legendEntryFontSize, ref this.seriesNameChanged);
		this.theGraph.updateCacheAndFlagFloat(ref this.cachedLegendEntryLinkSpacing, this.legendEntryLinkSpacing, ref this.legendEntryLinkSpacingChanged);
		this.theGraph.updateCacheAndFlagFloat(ref this.cachedLinePadding, this.linePadding, ref this.linePaddingChanged);
	}

	public void setCacheFlags(bool val)
	{
		this.pointValuesChanged = val;
		this.hidePointsChanged = val;
		this.hideLinesChanged = val;
		this.lineColorChanged = val;
		this.pointColorChanged = val;
		this.lineScaleChanged = val;
		this.pointWidthHeightChanged = val;
		this.prefabChanged = val;
		this.seriesNameChanged = val;
		this.legendEntryLinkSpacingChanged = val;
		this.linePaddingChanged = val;
	}

	public void UpdateTotalValues()
	{
		if (this.pointValuesChanged)
		{
			int num = 0;
			for (int i = 0; i < this.theGraph.lineSeries.Count; i++)
			{
				if (this.theGraph.activeInHierarchy(this.theGraph.lineSeries[i]))
				{
					WMG_Series component = this.theGraph.lineSeries[i].GetComponent<WMG_Series>();
					if (num < component.pointValues.Count)
					{
						num = component.pointValues.Count;
					}
				}
			}
			for (int j = 0; j < num; j++)
			{
				if (this.theGraph.TotalPointValues.Count <= j)
				{
					this.theGraph.TotalPointValues.Add(0f);
				}
				this.theGraph.TotalPointValues[j] = 0f;
				for (int k = 0; k < this.theGraph.lineSeries.Count; k++)
				{
					if (this.theGraph.activeInHierarchy(this.theGraph.lineSeries[k]))
					{
						WMG_Series component2 = this.theGraph.lineSeries[k].GetComponent<WMG_Series>();
						if (component2.pointValues.Count > j)
						{
							if (this.theGraph.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
							{
								List<float> totalPointValues;
								List<float> list = totalPointValues = this.theGraph.TotalPointValues;
								int index2;
								int index = index2 = j;
								float num2 = totalPointValues[index2];
								list[index] = num2 + (component2.pointValues[j].y - this.theGraph.yAxisMinValue);
							}
							else
							{
								List<float> totalPointValues2;
								List<float> list2 = totalPointValues2 = this.theGraph.TotalPointValues;
								int index2;
								int index3 = index2 = j;
								float num2 = totalPointValues2[index2];
								list2[index3] = num2 + (component2.pointValues[j].y - this.theGraph.xAxisMinValue);
							}
						}
					}
				}
			}
		}
	}

	public void UpdateHidePoints()
	{
		if (this.hidePointsChanged)
		{
			for (int i = 0; i < this.pointValues.Count; i++)
			{
				if (this.hidePoints)
				{
					this.theGraph.SetActive(this.points[i], false);
				}
				else
				{
					this.theGraph.SetActive(this.points[i], true);
				}
			}
			if (this.hidePoints)
			{
				this.theGraph.SetActive(this.legendEntryNode, false);
			}
			else
			{
				this.theGraph.SetActive(this.legendEntryNode, true);
			}
		}
	}

	public void UpdateHideLines()
	{
		if (this.hideLinesChanged)
		{
			for (int i = 0; i < this.lines.Count; i++)
			{
				if (this.hideLines || this.theGraph.graphType != WMG_Axis_Graph.graphTypes.line)
				{
					this.theGraph.SetActive(this.lines[i], false);
				}
				else
				{
					this.theGraph.SetActive(this.lines[i], true);
				}
			}
			if (this.hideLines || this.theGraph.graphType != WMG_Axis_Graph.graphTypes.line)
			{
				this.theGraph.SetActive(this.legendEntryLink, false);
			}
			else
			{
				this.theGraph.SetActive(this.legendEntryLink, true);
			}
		}
	}

	public void UpdateLineColor()
	{
		if (this.lineColorChanged)
		{
			for (int i = 0; i < this.lines.Count; i++)
			{
				WMG_Link component = this.lines[i].GetComponent<WMG_Link>();
				this.theGraph.changeSpriteColor(component.objectToColor, this.lineColor);
			}
			WMG_Link component2 = this.legendEntryLink.GetComponent<WMG_Link>();
			this.theGraph.changeSpriteColor(component2.objectToColor, this.lineColor);
		}
	}

	public void UpdatePointColor()
	{
		if (this.pointColorChanged)
		{
			for (int i = 0; i < this.pointValues.Count; i++)
			{
				WMG_Node component = this.points[i].GetComponent<WMG_Node>();
				this.theGraph.changeSpriteColor(component.objectToColor, this.pointColor);
			}
			WMG_Node component2 = this.legendEntryNode.GetComponent<WMG_Node>();
			this.theGraph.changeSpriteColor(component2.objectToColor, this.pointColor);
		}
	}

	public void UpdateLineScale()
	{
		if (this.lineScaleChanged)
		{
			for (int i = 0; i < this.lines.Count; i++)
			{
				WMG_Link component = this.lines[i].GetComponent<WMG_Link>();
				component.objectToScale.transform.localScale = new Vector3(this.lineScale, component.objectToScale.transform.localScale.y, component.objectToScale.transform.localScale.z);
			}
			WMG_Link component2 = this.legendEntryLink.GetComponent<WMG_Link>();
			component2.objectToScale.transform.localScale = new Vector3(this.lineScale, component2.objectToScale.transform.localScale.y, component2.objectToScale.transform.localScale.z);
		}
	}

	public void UpdatePointWidthHeight()
	{
		if (this.pointWidthHeightChanged)
		{
			if (this.theGraph.graphType == WMG_Axis_Graph.graphTypes.line)
			{
				for (int i = 0; i < this.pointValues.Count; i++)
				{
					WMG_Node component = this.points[i].GetComponent<WMG_Node>();
					this.theGraph.changeSpriteHeight(component.objectToColor, Mathf.RoundToInt(this.pointWidthHeight));
					this.theGraph.changeSpriteWidth(component.objectToColor, Mathf.RoundToInt(this.pointWidthHeight));
				}
			}
			WMG_Node component2 = this.legendEntryNode.GetComponent<WMG_Node>();
			this.theGraph.changeSpriteHeight(component2.objectToColor, Mathf.RoundToInt(this.pointWidthHeight));
			this.theGraph.changeSpriteWidth(component2.objectToColor, Mathf.RoundToInt(this.pointWidthHeight));
			if (this.theGraph.isDaikon())
			{
				this.theGraph.changeSpriteHeight(this.legendEntryNodeLeft, Mathf.RoundToInt(this.pointWidthHeight));
				this.theGraph.changeSpriteWidth(this.legendEntryNodeLeft, Mathf.RoundToInt(this.pointWidthHeight));
				this.theGraph.changeSpriteHeight(this.legendEntryNodeRight, Mathf.RoundToInt(this.pointWidthHeight));
				this.theGraph.changeSpriteWidth(this.legendEntryNodeRight, Mathf.RoundToInt(this.pointWidthHeight));
			}
		}
	}

	public void UpdatePrefabType()
	{
		if (this.prefabChanged)
		{
			if (this.theGraph.graphType == WMG_Axis_Graph.graphTypes.line)
			{
				this.nodePrefab = this.theGraph.pointPrefabs[this.pointPrefab];
			}
			else
			{
				this.nodePrefab = this.theGraph.barPrefab;
			}
			for (int i = this.points.Count - 1; i >= 0; i--)
			{
				if (this.points[i] != null)
				{
					WMG_Node component = this.points[i].GetComponent<WMG_Node>();
					foreach (GameObject item in component.links)
					{
						this.lines.Remove(item);
					}
					this.theGraph.DeleteNode(component);
					this.points.RemoveAt(i);
				}
			}
			if (this.legendEntryNode != null)
			{
				this.theGraph.DeleteNode(this.legendEntryNode.GetComponent<WMG_Node>());
				this.theGraph.DeleteLink(this.legendEntryLink.GetComponent<WMG_Link>());
			}
		}
	}

	public void UpdateSeriesName()
	{
		if (this.seriesNameChanged)
		{
			WMG_Node component = this.legendEntryParent.GetComponent<WMG_Node>();
			this.theGraph.changeLabelText(component.objectToLabel, this.seriesName);
			component.objectToLabel.transform.localScale = new Vector3(this.legendEntryFontSize, this.legendEntryFontSize, 1f);
		}
	}

	public void UpdateLegendEntry()
	{
		if (this.legendEntryLinkSpacingChanged)
		{
			this.theGraph.changeSpritePositionRelativeToObjBy(this.legendEntryNodeLeft, this.legendEntryNode, new Vector3(-this.legendEntryLinkSpacing, 0f, 0f));
			this.theGraph.changeSpritePositionRelativeToObjBy(this.legendEntryNodeRight, this.legendEntryNode, new Vector3(this.legendEntryLinkSpacing, 0f, 0f));
			WMG_Link component = this.legendEntryLink.GetComponent<WMG_Link>();
			component.Reposition();
		}
	}

	public void UpdateLinePadding()
	{
		if (this.linePaddingChanged)
		{
			for (int i = 0; i < this.points.Count; i++)
			{
				this.points[i].GetComponent<WMG_Node>().radius = -1f * this.linePadding;
			}
			for (int j = 0; j < this.lines.Count; j++)
			{
				this.lines[j].GetComponent<WMG_Link>().Reposition();
			}
		}
	}

	public void CreateOrDeleteSpritesBasedOnPointValues()
	{
		if (this.realTimeRunning)
		{
			this.DoRealTimeUpdate();
		}
		if (this.pointValuesChanged)
		{
			for (int i = 0; i < this.pointValues.Count; i++)
			{
				if (this.points.Count <= i)
				{
					GameObject gameObject = this.theGraph.CreateNode(this.nodePrefab, this.nodeParent);
					this.theGraph.addNodeClickEvent(gameObject);
					this.theGraph.addNodeMouseEnterEvent(gameObject);
					this.theGraph.addNodeMouseLeaveEvent(gameObject);
					gameObject.GetComponent<WMG_Node>().radius = -1f * this.linePadding;
					this.theGraph.SetActive(gameObject, false);
					this.points.Add(gameObject);
					if (i > 0)
					{
						WMG_Node component = this.points[i - 1].GetComponent<WMG_Node>();
						gameObject = this.theGraph.CreateLink(component, gameObject, this.theGraph.linkPrefabs[this.linkPrefab], this.linkParent);
						this.theGraph.addLinkClickEvent(gameObject);
						this.theGraph.addLinkMouseEnterEvent(gameObject);
						this.theGraph.addLinkMouseLeaveEvent(gameObject);
						this.theGraph.SetActive(gameObject, false);
						this.lines.Add(gameObject);
					}
				}
			}
			for (int j = this.points.Count - 1; j >= 0; j--)
			{
				if (this.points[j] != null && j >= this.pointValues.Count)
				{
					WMG_Node component2 = this.points[j].GetComponent<WMG_Node>();
					foreach (GameObject item in component2.links)
					{
						this.lines.Remove(item);
					}
					this.theGraph.DeleteNode(component2);
					this.points.RemoveAt(j);
				}
				if (j > 1 && j < this.pointValues.Count - 1)
				{
					WMG_Node component3 = this.points[0].GetComponent<WMG_Node>();
					WMG_Node component4 = this.points[j].GetComponent<WMG_Node>();
					WMG_Link link = this.theGraph.GetLink(component3, component4);
					if (link != null)
					{
						this.lines.Remove(link.gameObject);
						this.theGraph.DeleteLink(link);
					}
				}
			}
			if (this.points.Count > 2)
			{
				WMG_Node component5 = this.points[0].GetComponent<WMG_Node>();
				WMG_Node component6 = this.points[this.points.Count - 1].GetComponent<WMG_Node>();
				WMG_Link link2 = this.theGraph.GetLink(component5, component6);
				if (this.connectFirstToLast && link2 == null)
				{
					GameObject gameObject2 = this.theGraph.CreateLink(component5, component6.gameObject, this.theGraph.linkPrefabs[this.linkPrefab], this.linkParent);
					this.theGraph.addLinkClickEvent(gameObject2);
					this.theGraph.addLinkMouseEnterEvent(gameObject2);
					this.theGraph.addLinkMouseLeaveEvent(gameObject2);
					this.theGraph.SetActive(gameObject2, false);
					this.lines.Add(gameObject2);
				}
				if (!this.connectFirstToLast && link2 != null)
				{
					this.lines.Remove(link2.gameObject);
					this.theGraph.DeleteLink(link2);
				}
			}
			if (this.legendEntryNode == null)
			{
				this.legendEntryNode = this.theGraph.CreateNode(this.nodePrefab, this.legendEntryParent);
				this.theGraph.addNodeClickEvent_Leg(this.legendEntryNode);
				this.theGraph.addNodeMouseEnterEvent_Leg(this.legendEntryNode);
				this.theGraph.addNodeMouseLeaveEvent_Leg(this.legendEntryNode);
				WMG_Node component7 = this.legendEntryNode.GetComponent<WMG_Node>();
				this.theGraph.changeSpritePivot(component7.objectToColor, WMG_GUI_Functions.WMGpivotTypes.Center);
				component7.Reposition(0f, 0f);
				this.legendEntryLink = this.theGraph.CreateLink(this.legendEntryNodeRight.GetComponent<WMG_Node>(), this.legendEntryNodeLeft, this.theGraph.linkPrefabs[this.linkPrefab], this.legendEntryParent);
				this.theGraph.addLinkClickEvent_Leg(this.legendEntryLink);
				this.theGraph.addLinkMouseEnterEvent_Leg(this.legendEntryLink);
				this.theGraph.addLinkMouseLeaveEvent_Leg(this.legendEntryLink);
				this.theGraph.bringSpriteToFront(this.legendEntryNode);
			}
		}
	}

	public void UpdateSprites(List<GameObject> prevPoints)
	{
		if (this.pointValuesChanged)
		{
			if (this.AutoUpdateXDistBetween)
			{
				if (this.theGraph.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
				{
					this.xDistBetweenPoints = this.theGraph.xAxisLength / (float)this.points.Count;
				}
				else
				{
					this.xDistBetweenPoints = this.theGraph.yAxisLength / (float)this.points.Count;
				}
				this.cachedXDistBetweenPoints = this.xDistBetweenPoints;
			}
			for (int i = 0; i < this.points.Count; i++)
			{
				if (i >= this.pointValues.Count)
				{
					break;
				}
				float num = 0f;
				float num2 = 0f;
				if (this.UseXDistBetweenToSpace)
				{
					if (i > 0)
					{
						if (this.theGraph.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
						{
							num = this.theGraph.getSpritePositionX(this.points[i - 1]) + this.xDistBetweenPoints + this.theGraph.getSpriteOffsetX(this.points[i]);
							num2 = (this.pointValues[i].y - this.theGraph.yAxisMinValue) / (this.theGraph.yAxisMaxValue - this.theGraph.yAxisMinValue) * this.theGraph.yAxisLength;
						}
						else
						{
							num = (this.pointValues[i].y - this.theGraph.xAxisMinValue) / (this.theGraph.xAxisMaxValue - this.theGraph.xAxisMinValue) * this.theGraph.xAxisLength;
							num2 = this.theGraph.getSpritePositionY(this.points[i - 1]) + this.xDistBetweenPoints - (this.theGraph.getSpriteFactorY(this.points[i]) - 1f) * this.theGraph.barWidth;
						}
					}
					else if (this.theGraph.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
					{
						num2 = (this.pointValues[i].y - this.theGraph.yAxisMinValue) / (this.theGraph.yAxisMaxValue - this.theGraph.yAxisMinValue) * this.theGraph.yAxisLength;
					}
					else
					{
						num = (this.pointValues[i].y - this.theGraph.xAxisMinValue) / (this.theGraph.xAxisMaxValue - this.theGraph.xAxisMinValue) * this.theGraph.xAxisLength;
					}
				}
				else if (i < this.pointValues.Count)
				{
					if (this.theGraph.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
					{
						num = (this.pointValues[i].x - this.theGraph.xAxisMinValue) / (this.theGraph.xAxisMaxValue - this.theGraph.xAxisMinValue) * this.theGraph.xAxisLength;
						num2 = (this.pointValues[i].y - this.theGraph.yAxisMinValue) / (this.theGraph.yAxisMaxValue - this.theGraph.yAxisMinValue) * this.theGraph.yAxisLength;
					}
					else
					{
						num = (this.pointValues[i].y - this.theGraph.xAxisMinValue) / (this.theGraph.xAxisMaxValue - this.theGraph.xAxisMinValue) * this.theGraph.xAxisLength;
						num2 = (this.pointValues[i].x - this.theGraph.yAxisMinValue) / (this.theGraph.yAxisMaxValue - this.theGraph.yAxisMinValue) * this.theGraph.yAxisLength;
					}
				}
				if (this.theGraph.graphType != WMG_Axis_Graph.graphTypes.line)
				{
					if (this.theGraph.graphType == WMG_Axis_Graph.graphTypes.bar_stacked_percent && this.theGraph.TotalPointValues.Count > i)
					{
						if (this.theGraph.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
						{
							num2 = (this.pointValues[i].y - this.theGraph.yAxisMinValue) / this.theGraph.TotalPointValues[i] * this.theGraph.yAxisLength;
						}
						else
						{
							num = (this.pointValues[i].y - this.theGraph.xAxisMinValue) / this.theGraph.TotalPointValues[i] * this.theGraph.xAxisLength;
						}
					}
					WMG_Node component = this.points[i].GetComponent<WMG_Node>();
					if (this.theGraph.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
					{
						this.theGraph.changeSpriteHeight(component.objectToColor, Mathf.RoundToInt(num2));
						this.theGraph.changeSpriteWidth(component.objectToColor, Mathf.RoundToInt(this.theGraph.barWidth));
						num2 -= this.theGraph.getSpriteOffsetY(this.points[i]);
						num2 -= (this.theGraph.getSpriteFactorY(this.points[i]) - 1f) * -this.theGraph.getSpriteHeight(this.points[i]);
						if (prevPoints != null && i < prevPoints.Count)
						{
							num2 += this.theGraph.getSpritePositionY(prevPoints[i]);
							num2 += (this.theGraph.getSpriteFactorY(this.points[i]) - 1f) * -this.theGraph.getSpriteHeight(prevPoints[i]);
						}
					}
					else
					{
						this.theGraph.changeSpriteHeight(component.objectToColor, Mathf.RoundToInt(this.theGraph.barWidth));
						this.theGraph.changeSpriteWidth(component.objectToColor, Mathf.RoundToInt(num));
						num = 0f;
						num2 -= this.theGraph.barWidth;
						if (prevPoints != null && i < prevPoints.Count)
						{
							num += this.theGraph.getSpritePositionX(prevPoints[i]);
							num += this.theGraph.getSpriteWidth(prevPoints[i]);
						}
					}
				}
				this.theGraph.changeSpritePositionTo(this.points[i], new Vector3(num, num2, 0f));
			}
			for (int j = 0; j < this.lines.Count; j++)
			{
				WMG_Link component2 = this.lines[j].GetComponent<WMG_Link>();
				component2.Reposition();
			}
		}
	}

	public void StartRealTimeUpdate()
	{
		if (this.realTimeRunning)
		{
			return;
		}
		if (this.realTimeObject != null)
		{
			this.realTimeComponent = this.realTimeObject.GetComponent(this.realTimeComponentName);
			if (this.realTimeComponent != null)
			{
				if (this.realTimePropertyName == string.Empty)
				{
					try
					{
						object obj = this.realTimeComponent.GetType().GetField(this.realTimeFieldName);
						if (obj != null)
						{
							this.realTimeIsField = true;
						}
						obj = this.realTimeComponent.GetType().GetProperty(this.realTimeFieldName);
						if (obj != null)
						{
							this.realTimeIsProperty = true;
						}
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.Log("Invalid Component Field / Component Property: " + ex.Message);
					}
				}
				else
				{
					try
					{
						object obj = this.realTimeComponent.GetType().GetProperty(this.realTimePropertyName).GetValue(this.realTimeComponent, null).GetType().GetField(this.realTimeFieldName);
						if (obj != null)
						{
							this.realTimeIsPropertyField = true;
						}
					}
					catch (Exception ex2)
					{
						UnityEngine.Debug.Log("Invalid Component Property's Field: " + ex2.Message);
					}
				}
			}
		}
		if (this.realTimeIsField || this.realTimeIsProperty || this.realTimeIsPropertyField)
		{
			this.realTimeRunning = true;
			this.pointValues = new List<Vector2>();
			this.pointValues.Add(new Vector2(0f, this.getRealTimeRefVal()));
			this.pointValuesChanged = true;
			this.realTimeLoopVar = 0f;
			if (this.theGraph.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
			{
				this.realTimeOrigMax = this.theGraph.xAxisMaxValue;
			}
			else
			{
				this.realTimeOrigMax = this.theGraph.yAxisMaxValue;
			}
		}
	}

	public void StopRealTimeUpdate()
	{
		this.realTimeRunning = false;
		this.realTimeIsField = false;
		this.realTimeIsProperty = false;
		this.realTimeIsPropertyField = false;
	}

	private void DoRealTimeUpdate()
	{
		float num = 0.0166f;
		this.realTimeLoopVar += num;
		float realTimeRefVal = this.getRealTimeRefVal();
		if (this.pointValues.Count > 1)
		{
			float num2 = (this.pointValues[this.pointValues.Count - 1].y - this.pointValues[this.pointValues.Count - 2].y) / (this.pointValues[this.pointValues.Count - 1].x - this.pointValues[this.pointValues.Count - 2].x);
			float num3 = (realTimeRefVal - this.pointValues[this.pointValues.Count - 2].y) / (this.realTimeLoopVar - this.pointValues[this.pointValues.Count - 2].x);
			if (Mathf.Abs(num2 - num3) <= Mathf.Abs(num2) / 1000f)
			{
				this.pointValues[this.pointValues.Count - 1] = new Vector2(this.realTimeLoopVar, realTimeRefVal);
			}
			else
			{
				this.pointValues.Add(new Vector2(this.realTimeLoopVar, realTimeRefVal));
			}
		}
		else
		{
			this.pointValues.Add(new Vector2(this.realTimeLoopVar, realTimeRefVal));
		}
		if (this.pointValues.Count > 1 && this.pointValues[this.pointValues.Count - 1].x > this.realTimeOrigMax)
		{
			if (this.theGraph.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
			{
				this.theGraph.xAxisMinValue = this.realTimeLoopVar - this.realTimeOrigMax;
				this.theGraph.xAxisMaxValue = this.realTimeLoopVar;
			}
			else
			{
				this.theGraph.yAxisMinValue = this.realTimeLoopVar - this.realTimeOrigMax;
				this.theGraph.yAxisMaxValue = this.realTimeLoopVar;
			}
			float x = this.pointValues[0].x;
			float x2 = this.pointValues[1].x;
			float y = this.pointValues[0].y;
			float y2 = this.pointValues[1].y;
			if (Mathf.Approximately(x + num, x2))
			{
				this.pointValues.RemoveAt(0);
			}
			else
			{
				this.pointValues[0] = new Vector2(x + num, y + (y2 - y) / (x2 - x) * num);
			}
		}
	}

	private float getRealTimeRefVal()
	{
		if (this.realTimeIsField)
		{
			return (float)this.realTimeComponent.GetType().GetField(this.realTimeFieldName).GetValue(this.realTimeComponent);
		}
		if (this.realTimeIsProperty)
		{
			return (float)this.realTimeComponent.GetType().GetProperty(this.realTimeFieldName).GetValue(this.realTimeComponent, null);
		}
		if (this.realTimeIsPropertyField)
		{
			object value = this.realTimeComponent.GetType().GetProperty(this.realTimePropertyName).GetValue(this.realTimeComponent, null);
			return (float)value.GetType().GetField(this.realTimeFieldName).GetValue(value);
		}
		return 0f;
	}

	public void deleteAllNodesFromGraphManager()
	{
		for (int i = this.points.Count - 1; i >= 0; i--)
		{
			this.theGraph.DeleteNode(this.points[i].GetComponent<WMG_Node>());
		}
		this.theGraph.DeleteNode(this.legendEntryNodeLeft.GetComponent<WMG_Node>());
		this.theGraph.DeleteNode(this.legendEntryNodeRight.GetComponent<WMG_Node>());
		this.theGraph.DeleteNode(this.legendEntryNode.GetComponent<WMG_Node>());
		this.theGraph.DeleteNode(this.legendEntryParent.GetComponent<WMG_Node>());
	}

	public WMG_Axis_Graph theGraph;

	public GameObject linkParent;

	public GameObject nodeParent;

	public int pointPrefab;

	public int linkPrefab;

	public List<Vector2> pointValues;

	public bool UseXDistBetweenToSpace;

	public bool AutoUpdateXDistBetween;

	public float xDistBetweenPoints;

	public bool hidePoints;

	public bool hideLines;

	public bool connectFirstToLast;

	public string seriesName;

	public float lineScale;

	public float linePadding;

	public float pointWidthHeight;

	public Color lineColor;

	public Color pointColor;

	public UnityEngine.Object legendEntryPrefab;

	public UnityEngine.Object legendEntryEmptyNodePrefab;

	public float legendEntryLinkSpacing;

	public float legendEntryFontSize = 0.75f;

	public GameObject realTimeObject;

	public string realTimeComponentName;

	public string realTimeFieldName;

	public string realTimePropertyName;

	private UnityEngine.Object nodePrefab;

	private GameObject legendEntryParent;

	private GameObject legendEntryNode;

	private GameObject legendEntryNodeLeft;

	private GameObject legendEntryNodeRight;

	private GameObject legendEntryLink;

	private List<GameObject> points = new List<GameObject>();

	private List<GameObject> lines = new List<GameObject>();

	private WMG_Axis_Graph.graphTypes cachedSeriesType;

	private List<Vector2> cachedPointValues = new List<Vector2>();

	private bool cachedHidePoints;

	private bool cachedHideLines;

	private bool cachedConnectFirstToLast;

	private Color cachedLineColor;

	private Color cachedPointColor;

	private float cachedLineScale;

	private float cachedPointWidthHeight;

	private bool cachedUseXDistBetweenToSpace;

	private bool cachedAutoUpdateXDistBetween;

	private float cachedXDistBetweenPoints;

	private int cachedPointPrefab;

	private int cachedLinkPrefab;

	private string cachedSeriesName;

	private float cachedLegendEntryLinkSpacing;

	private float cachedLegendEntryFontSize;

	private float cachedLinePadding;

	private bool pointValuesChanged;

	private bool hidePointsChanged;

	private bool hideLinesChanged;

	private bool lineColorChanged;

	private bool pointColorChanged;

	private bool lineScaleChanged;

	private bool pointWidthHeightChanged;

	private bool prefabChanged;

	private bool seriesNameChanged;

	private bool legendEntryLinkSpacingChanged;

	private bool linePaddingChanged;

	private Component realTimeComponent;

	private bool realTimeIsField;

	private bool realTimeIsProperty;

	private bool realTimeIsPropertyField;

	private bool realTimeRunning;

	private float realTimeLoopVar;

	private float realTimeOrigMax;
}
