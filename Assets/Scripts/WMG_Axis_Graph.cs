using System;
using System.Collections.Generic;
using Holoville.HOTween;
using UnityEngine;

public class WMG_Axis_Graph : WMG_Graph_Manager
{
	private void Start()
	{
		this.checkCache();
		this.setCacheFlags(true);
		this.orientationTypeChanged = false;
	}

	private void LateUpdate()
	{
		this.checkCache();
		this.refreshGraph();
		this.refreshSeries();
		this.setCacheFlags(false);
	}

	public void refreshGraph()
	{
		this.UpdateOrientation();
		this.UpdateAxesMinMaxValues();
		this.UpdateAxesType();
		this.UpdateGrids();
		this.UpdateAxes();
		this.UpdateAxesLabels();
		this.UpdateSeriesParentPositions();
		this.UpdateLineSeriesLegends();
		this.UpdateBackground();
	}

	public void refreshSeries()
	{
		if (this.yAxisMaxValue <= this.yAxisMinValue || this.xAxisMaxValue <= this.xAxisMinValue)
		{
			return;
		}
		for (int i = 0; i < this.lineSeries.Count; i++)
		{
			if (base.activeInHierarchy(this.lineSeries[i]))
			{
				WMG_Series component = this.lineSeries[i].GetComponent<WMG_Series>();
				List<GameObject> prevPoints = null;
				if (i > 0 && (this.graphType == WMG_Axis_Graph.graphTypes.bar_stacked || this.graphType == WMG_Axis_Graph.graphTypes.bar_stacked_percent) && base.activeInHierarchy(this.lineSeries[i - 1]))
				{
					WMG_Series component2 = this.lineSeries[i - 1].GetComponent<WMG_Series>();
					prevPoints = component2.getPoints();
				}
				component.UpdatePrefabType();
				component.UpdateTotalValues();
				component.CreateOrDeleteSpritesBasedOnPointValues();
				component.UpdateLineColor();
				component.UpdatePointColor();
				component.UpdateLineScale();
				component.UpdatePointWidthHeight();
				component.UpdateHideLines();
				component.UpdateHidePoints();
				component.UpdateSeriesName();
				component.UpdateLegendEntry();
				component.UpdateLinePadding();
				component.UpdateSprites(prevPoints);
			}
		}
	}

	private void checkCache()
	{
		if (this.cachedOrientationType != this.orientationType)
		{
			this.cachedOrientationType = this.orientationType;
			this.orientationTypeChanged = true;
		}
		if (this.cachedAxesType != this.axesType)
		{
			this.cachedAxesType = this.axesType;
			this.axesTypeChanged = true;
		}
		if (this.cachedGraphType != this.graphType)
		{
			this.cachedGraphType = this.graphType;
			this.graphTypeChanged = true;
		}
		this.updateCacheAndFlagFloat(ref this.cachedYAxisMaxValue, this.yAxisMaxValue, ref this.yAxisMaxValueChanged);
		this.updateCacheAndFlagFloat(ref this.cachedYAxisMinValue, this.yAxisMinValue, ref this.yAxisMinValueChanged);
		this.updateCacheAndFlagFloat(ref this.cachedYAxisLength, this.yAxisLength, ref this.yAxisLengthChanged);
		this.updateCacheAndFlagInt(ref this.cachedYAxisNumTicks, this.yAxisNumTicks, ref this.yAxisNumTicksChanged);
		this.updateCacheAndFlagFloat(ref this.cachedXAxisMaxValue, this.xAxisMaxValue, ref this.xAxisMaxValueChanged);
		this.updateCacheAndFlagFloat(ref this.cachedXAxisMinValue, this.xAxisMinValue, ref this.xAxisMinValueChanged);
		this.updateCacheAndFlagFloat(ref this.cachedXAxisLength, this.xAxisLength, ref this.xAxisLengthChanged);
		this.updateCacheAndFlagInt(ref this.cachedXAxisNumTicks, this.xAxisNumTicks, ref this.xAxisNumTicksChanged);
		this.updateCacheAndFlagBool(ref this.cachedYMinMaxAutoGrow[0], this.yMinMaxAutoGrow[0], ref this.autoGrowShrinkChanged);
		this.updateCacheAndFlagBool(ref this.cachedYMinMaxAutoGrow[1], this.yMinMaxAutoGrow[1], ref this.autoGrowShrinkChanged);
		this.updateCacheAndFlagBool(ref this.cachedYMinMaxAutoShrink[0], this.yMinMaxAutoShrink[0], ref this.autoGrowShrinkChanged);
		this.updateCacheAndFlagBool(ref this.cachedYMinMaxAutoShrink[1], this.yMinMaxAutoShrink[1], ref this.autoGrowShrinkChanged);
		this.updateCacheAndFlagBool(ref this.cachedXMinMaxAutoGrow[0], this.xMinMaxAutoGrow[0], ref this.autoGrowShrinkChanged);
		this.updateCacheAndFlagBool(ref this.cachedXMinMaxAutoGrow[1], this.xMinMaxAutoGrow[1], ref this.autoGrowShrinkChanged);
		this.updateCacheAndFlagBool(ref this.cachedXMinMaxAutoShrink[0], this.xMinMaxAutoShrink[0], ref this.autoGrowShrinkChanged);
		this.updateCacheAndFlagBool(ref this.cachedXMinMaxAutoShrink[1], this.xMinMaxAutoShrink[1], ref this.autoGrowShrinkChanged);
		this.updateCacheAndFlagFloat(ref this.cachedAutoShrinkAtPercent, this.autoShrinkAtPercent, ref this.autoGrowShrinkChanged);
		this.updateCacheAndFlagFloat(ref this.cachedAutoGrowAndShrinkByPercent, this.autoGrowAndShrinkByPercent, ref this.autoGrowShrinkChanged);
		this.updateCacheAndFlagFloat(ref this.cachedBarWidth, this.barWidth, ref this.barWidthChanged);
		this.updateCacheAndFlagInt(ref this.cachedAxisWidth, this.axisWidth, ref this.axisWidthChanged);
		this.updateCacheAndFlagBool(ref this.cachedHideXTicks, this.hideXTicks, ref this.hideXTicksChanged);
		this.updateCacheAndFlagBool(ref this.cachedHideYTicks, this.hideYTicks, ref this.hideYTicksChanged);
		this.updateCacheAndFlagBool(ref this.cachedHideXLabels, this.hideXLabels, ref this.hideXLabelsChanged);
		this.updateCacheAndFlagBool(ref this.cachedHideYLabels, this.hideYLabels, ref this.hideYLabelsChanged);
		this.updateCacheAndFlagBool(ref this.cachedSetYLabelsUsingMaxMin, this.SetYLabelsUsingMaxMin, ref this.SetYLabelsUsingMaxMinChanged);
		this.updateCacheAndFlagInt(ref this.cachedNumDecimalsYAxisLabels, this.numDecimalsYAxisLabels, ref this.numDecimalsYAxisLabelsChanged);
		this.updateCacheAndFlagBool(ref this.cachedSetXLabelsUsingMaxMin, this.SetXLabelsUsingMaxMin, ref this.SetXLabelsUsingMaxMinChanged);
		this.updateCacheAndFlagInt(ref this.cachedNumDecimalsXAxisLabels, this.numDecimalsXAxisLabels, ref this.numDecimalsXAxisLabelsChanged);
		this.updateCacheAndFlagFloat(ref this.cachedYAxisLabelSize, this.yAxisLabelSize, ref this.yAxisLabelSizeChanged);
		this.updateCacheAndFlagFloat(ref this.cachedXAxisLabelSize, this.xAxisLabelSize, ref this.xAxisLabelSizeChanged);
		this.updateCacheAndFlagBool(ref this.cachedXAxisArrows[0], this.xAxisArrows[0], ref this.xAxisArrowsChanged);
		this.updateCacheAndFlagBool(ref this.cachedXAxisArrows[1], this.xAxisArrows[1], ref this.xAxisArrowsChanged);
		this.updateCacheAndFlagBool(ref this.cachedYAxisArrows[0], this.yAxisArrows[0], ref this.yAxisArrowsChanged);
		this.updateCacheAndFlagBool(ref this.cachedYAxisArrows[1], this.yAxisArrows[1], ref this.yAxisArrowsChanged);
		this.updateCacheAndFlagFloat(ref this.cachedXAxisLinePadding, this.xAxisLinePadding, ref this.xAxisLinePaddingChanged);
		this.updateCacheAndFlagFloat(ref this.cachedYAxisLinePadding, this.yAxisLinePadding, ref this.yAxisLinePaddingChanged);
		this.updateCacheAndFlagBool(ref this.cachedHideYTick, this.hideYTick, ref this.hideYTickChanged);
		this.updateCacheAndFlagBool(ref this.cachedHideXTick, this.hideXTick, ref this.hideXTickChanged);
		this.updateCacheAndFlagStringList(ref this.cachedYAxisLabels, this.yAxisLabels, ref this.yAxisLabelsChanged);
		this.updateCacheAndFlagStringList(ref this.cachedXAxisLabels, this.xAxisLabels, ref this.xAxisLabelsChanged);
		this.updateCacheAndFlagBool(ref this.cachedAutoCenterYAxisLabels, this.AutoCenterYAxisLabels, ref this.AutoCenterYAxisLabelsChanged);
		this.updateCacheAndFlagBool(ref this.cachedAutoCenterXAxisLabels, this.AutoCenterXAxisLabels, ref this.AutoCenterXAxisLabelsChanged);
		this.updateCacheAndFlagFloat(ref this.cachedYAxisLabelSpacingY, this.yAxisLabelSpacingY, ref this.yAxisLabelSpacingYChanged);
		this.updateCacheAndFlagFloat(ref this.cachedYAxisLabelSpacingX, this.yAxisLabelSpacingX, ref this.yAxisLabelSpacingXChanged);
		this.updateCacheAndFlagFloat(ref this.cachedXAxisLabelSpacingY, this.xAxisLabelSpacingY, ref this.xAxisLabelSpacingYChanged);
		this.updateCacheAndFlagFloat(ref this.cachedXAxisLabelSpacingX, this.xAxisLabelSpacingX, ref this.xAxisLabelSpacingXChanged);
		this.updateCacheAndFlagBool(ref this.cachedYAxisTicksRight, this.yAxisTicksRight, ref this.yAxisTicksRightChanged);
		this.updateCacheAndFlagBool(ref this.cachedXAxisTicksAbove, this.xAxisTicksAbove, ref this.xAxisTicksAboveChanged);
		this.updateCacheAndFlagInt(ref this.cachedXAxisYTick, this.xAxisYTick, ref this.xAxisYTickChanged);
		this.updateCacheAndFlagInt(ref this.cachedYAxisXTick, this.yAxisXTick, ref this.yAxisXTickChanged);
		if (this.cachedLegendType != this.legendType)
		{
			this.cachedLegendType = this.legendType;
			this.legendChanged = true;
		}
		if (this.cachedLegendPosition != this.legendPosition)
		{
			this.cachedLegendPosition = this.legendPosition;
			this.legendChanged = true;
		}
		this.updateCacheAndFlagBool(ref this.cachedHideLegendLabels, this.hideLegendLabels, ref this.legendChanged);
		this.updateCacheAndFlagFloat(ref this.cachedLegendEntrySpacingX, this.legendEntrySpacingX, ref this.legendChanged);
		this.updateCacheAndFlagFloat(ref this.cachedLegendEntrySpacingY, this.legendEntrySpacingY, ref this.legendChanged);
		this.updateCacheAndFlagFloat(ref this.cachedLegendParentOffsetX, this.legendParentOffsetX, ref this.legendChanged);
		this.updateCacheAndFlagFloat(ref this.cachedLegendParentOffsetY, this.legendParentOffsetY, ref this.legendChanged);
		this.updateCacheAndFlagFloat(ref this.cachedBackgroundPaddingLeft, this.backgroundPaddingLeft, ref this.backgroundPaddingChanged);
		this.updateCacheAndFlagFloat(ref this.cachedBackgroundPaddingRight, this.backgroundPaddingRight, ref this.backgroundPaddingChanged);
		this.updateCacheAndFlagFloat(ref this.cachedBackgroundPaddingTop, this.backgroundPaddingTop, ref this.backgroundPaddingChanged);
		this.updateCacheAndFlagFloat(ref this.cachedBackgroundPaddingBottom, this.backgroundPaddingBottom, ref this.backgroundPaddingChanged);
		this.updateCacheAndFlagInt(ref this.cachedNumYAxisLabels, this.yAxisTicks.GetComponent<WMG_Grid>().gridNumNodesY, ref this.numYAxisLabelsChanged);
		this.updateCacheAndFlagInt(ref this.cachedNumXAxisLabels, this.xAxisTicks.GetComponent<WMG_Grid>().gridNumNodesX, ref this.numXAxisLabelsChanged);
		for (int i = 0; i < this.lineSeries.Count; i++)
		{
			if (base.activeInHierarchy(this.lineSeries[i]))
			{
				WMG_Series component = this.lineSeries[i].GetComponent<WMG_Series>();
				component.checkCache();
				if (this.yAxisMaxValueChanged || this.yAxisMinValueChanged || this.yAxisLengthChanged || this.xAxisMaxValueChanged || this.xAxisMinValueChanged || this.xAxisLengthChanged || this.barWidthChanged)
				{
					component.setPointValuesChanged(true);
				}
				if (component.getPointValuesChanged())
				{
					this.aSeriesPointsChanged = true;
				}
			}
		}
	}

	private void setCacheFlags(bool val)
	{
		this.aSeriesPointsChanged = val;
		this.orientationTypeChanged = val;
		this.axesTypeChanged = val;
		this.graphTypeChanged = val;
		this.yAxisMaxValueChanged = val;
		this.yAxisMinValueChanged = val;
		this.yAxisLengthChanged = val;
		this.yAxisNumTicksChanged = val;
		this.xAxisMaxValueChanged = val;
		this.xAxisMinValueChanged = val;
		this.xAxisLengthChanged = val;
		this.xAxisNumTicksChanged = val;
		this.autoGrowShrinkChanged = val;
		this.barWidthChanged = val;
		this.axisWidthChanged = val;
		this.hideXTicksChanged = val;
		this.hideYTicksChanged = val;
		this.hideXLabelsChanged = val;
		this.hideYLabelsChanged = val;
		this.SetYLabelsUsingMaxMinChanged = val;
		this.numDecimalsYAxisLabelsChanged = val;
		this.SetXLabelsUsingMaxMinChanged = val;
		this.numDecimalsXAxisLabelsChanged = val;
		this.yAxisLabelSizeChanged = val;
		this.xAxisLabelSizeChanged = val;
		this.xAxisArrowsChanged = val;
		this.yAxisArrowsChanged = val;
		this.xAxisLinePaddingChanged = val;
		this.yAxisLinePaddingChanged = val;
		this.hideYTickChanged = val;
		this.hideXTickChanged = val;
		this.yAxisLabelsChanged = val;
		this.xAxisLabelsChanged = val;
		this.AutoCenterYAxisLabelsChanged = val;
		this.AutoCenterXAxisLabelsChanged = val;
		this.yAxisLabelSpacingYChanged = val;
		this.yAxisLabelSpacingXChanged = val;
		this.xAxisLabelSpacingYChanged = val;
		this.xAxisLabelSpacingXChanged = val;
		this.yAxisTicksRightChanged = val;
		this.xAxisTicksAboveChanged = val;
		this.xAxisYTickChanged = val;
		this.yAxisXTickChanged = val;
		this.legendChanged = val;
		this.backgroundPaddingChanged = val;
		this.numYAxisLabelsChanged = val;
		this.numXAxisLabelsChanged = val;
		for (int i = 0; i < this.lineSeries.Count; i++)
		{
			if (base.activeInHierarchy(this.lineSeries[i]))
			{
				WMG_Series component = this.lineSeries[i].GetComponent<WMG_Series>();
				component.setCacheFlags(val);
			}
		}
	}

	private void UpdateOrientation()
	{
		if (this.orientationTypeChanged)
		{
			this.SwapFloats(ref this.xAxisMaxValue, ref this.yAxisMaxValue);
			this.SwapFloats(ref this.xAxisMinValue, ref this.yAxisMinValue);
			this.SwapInts(ref this.xAxisNumTicks, ref this.yAxisNumTicks);
			this.SwapInts(ref this.numDecimalsXAxisLabels, ref this.numDecimalsYAxisLabels);
			this.SwapBools(ref this.xMinMaxAutoGrow[0], ref this.yMinMaxAutoGrow[0]);
			this.SwapBools(ref this.xMinMaxAutoGrow[1], ref this.yMinMaxAutoGrow[1]);
			this.SwapBools(ref this.xMinMaxAutoShrink[0], ref this.yMinMaxAutoShrink[0]);
			this.SwapBools(ref this.xMinMaxAutoShrink[1], ref this.yMinMaxAutoShrink[1]);
			this.SwapBools(ref this.SetXLabelsUsingMaxMin, ref this.SetYLabelsUsingMaxMin);
			this.SwapBools(ref this.AutoCenterXAxisLabels, ref this.AutoCenterYAxisLabels);
			this.SwapFloats(ref this.yAxisLabelSpacingY, ref this.xAxisLabelSpacingX);
			List<string> list = new List<string>(this.xAxisLabels);
			this.xAxisLabels = this.yAxisLabels;
			this.yAxisLabels = list;
		}
	}

	private void UpdateAxesType()
	{
		if (this.axesTypeChanged || this.yAxisNumTicksChanged || this.xAxisNumTicksChanged)
		{
			if (this.axesType == WMG_Axis_Graph.axesTypes.CENTER)
			{
				this.setAxesQuadrant1_2_3_4();
			}
			else if (this.axesType == WMG_Axis_Graph.axesTypes.I)
			{
				this.setAxesQuadrant1();
			}
			else if (this.axesType == WMG_Axis_Graph.axesTypes.II)
			{
				this.setAxesQuadrant2();
			}
			else if (this.axesType == WMG_Axis_Graph.axesTypes.III)
			{
				this.setAxesQuadrant3();
			}
			else if (this.axesType == WMG_Axis_Graph.axesTypes.IV)
			{
				this.setAxesQuadrant4();
			}
			else if (this.axesType == WMG_Axis_Graph.axesTypes.I_II)
			{
				this.setAxesQuadrant1_2();
			}
			else if (this.axesType == WMG_Axis_Graph.axesTypes.III_IV)
			{
				this.setAxesQuadrant3_4();
			}
			else if (this.axesType == WMG_Axis_Graph.axesTypes.II_III)
			{
				this.setAxesQuadrant2_3();
			}
			else if (this.axesType == WMG_Axis_Graph.axesTypes.I_IV)
			{
				this.setAxesQuadrant1_4();
			}
		}
		if (this.axesType == WMG_Axis_Graph.axesTypes.AUTO_ORIGIN && (this.xAxisMinValueChanged || this.xAxisMaxValueChanged || this.xAxisNumTicksChanged || this.xAxisYTickChanged || this.yAxisMinValueChanged || this.yAxisMaxValueChanged || this.yAxisNumTicksChanged || this.yAxisXTickChanged))
		{
			if (this.xAxisMinValue >= 0f)
			{
				this.yAxisXTick = 0;
			}
			else if (this.xAxisMaxValue <= 0f)
			{
				this.yAxisXTick = this.xAxisNumTicks - 1;
			}
			else
			{
				this.yAxisXTick = Mathf.RoundToInt(-this.xAxisMinValue / (this.xAxisMaxValue - this.xAxisMinValue) * (float)(this.xAxisNumTicks - 1));
			}
			if (this.yAxisXTick == 0 || this.yAxisXTick == this.xAxisNumTicks - 1)
			{
				this.hideYTick = false;
				if (this.yAxisXTick == 0)
				{
					this.yAxisTicksRight = false;
					this.xAxisArrows[0] = true;
					this.xAxisArrows[1] = false;
				}
				else
				{
					this.yAxisTicksRight = true;
					this.xAxisArrows[0] = false;
					this.xAxisArrows[1] = true;
				}
			}
			else
			{
				this.hideYTick = true;
				this.yAxisTicksRight = false;
				this.xAxisArrows[0] = true;
				this.xAxisArrows[1] = true;
			}
			if (this.yAxisMinValue >= 0f)
			{
				this.xAxisYTick = 0;
			}
			else if (this.yAxisMaxValue <= 0f)
			{
				this.xAxisYTick = this.yAxisNumTicks - 1;
			}
			else
			{
				this.xAxisYTick = Mathf.RoundToInt(-this.yAxisMinValue / (this.yAxisMaxValue - this.yAxisMinValue) * (float)(this.yAxisNumTicks - 1));
			}
			if (this.xAxisYTick == 0 || this.xAxisYTick == this.yAxisNumTicks - 1)
			{
				this.hideXTick = false;
				if (this.xAxisYTick == 0)
				{
					this.xAxisTicksAbove = false;
					this.yAxisArrows[0] = true;
					this.yAxisArrows[1] = false;
				}
				else
				{
					this.xAxisTicksAbove = true;
					this.yAxisArrows[0] = false;
					this.yAxisArrows[1] = true;
				}
			}
			else
			{
				this.hideXTick = true;
				this.xAxisTicksAbove = false;
				this.yAxisArrows[0] = true;
				this.yAxisArrows[1] = true;
			}
		}
	}

	private void UpdateAxesMinMaxValues()
	{
		if (this.autoGrowShrinkChanged || this.orientationTypeChanged || this.graphTypeChanged || this.aSeriesPointsChanged || this.yAxisMaxValueChanged || this.yAxisMinValueChanged || this.xAxisMaxValueChanged || this.xAxisMinValueChanged)
		{
			if (!this.xMinMaxAutoGrow[0] && !this.xMinMaxAutoGrow[1] && !this.xMinMaxAutoShrink[0] && !this.xMinMaxAutoShrink[1] && !this.yMinMaxAutoGrow[0] && !this.yMinMaxAutoGrow[1] && !this.yMinMaxAutoShrink[0] && !this.yMinMaxAutoShrink[1])
			{
				return;
			}
			float num = float.PositiveInfinity;
			float num2 = float.NegativeInfinity;
			float num3 = float.PositiveInfinity;
			float num4 = float.NegativeInfinity;
			for (int i = 0; i < this.lineSeries.Count; i++)
			{
				if (base.activeInHierarchy(this.lineSeries[i]))
				{
					WMG_Series component = this.lineSeries[i].GetComponent<WMG_Series>();
					if (this.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
					{
						for (int j = 0; j < component.pointValues.Count; j++)
						{
							if (component.pointValues[j].x < num)
							{
								num = component.pointValues[j].x;
							}
							if (component.pointValues[j].y < num3)
							{
								num3 = component.pointValues[j].y;
							}
							if (component.pointValues[j].x > num2)
							{
								num2 = component.pointValues[j].x;
							}
							if (component.pointValues[j].y > num4)
							{
								num4 = component.pointValues[j].y;
							}
							if (this.graphType == WMG_Axis_Graph.graphTypes.bar_stacked && this.totalPointValues[j] + this.yAxisMinValue > num4)
							{
								num4 = this.totalPointValues[j] + this.yAxisMinValue;
							}
						}
					}
					else
					{
						for (int k = 0; k < component.pointValues.Count; k++)
						{
							if (component.pointValues[k].y < num)
							{
								num = component.pointValues[k].y;
							}
							if (component.pointValues[k].x < num3)
							{
								num3 = component.pointValues[k].x;
							}
							if (component.pointValues[k].y > num2)
							{
								num2 = component.pointValues[k].y;
							}
							if (component.pointValues[k].x > num4)
							{
								num4 = component.pointValues[k].x;
							}
							if (this.graphType == WMG_Axis_Graph.graphTypes.bar_stacked && this.totalPointValues[k] + this.xAxisMinValue > num2)
							{
								num2 = this.totalPointValues[k] + this.xAxisMinValue;
							}
						}
					}
				}
			}
			if (this.yMinMaxAutoGrow[0] || this.yMinMaxAutoGrow[1] || this.yMinMaxAutoShrink[0] || this.yMinMaxAutoShrink[1])
			{
				if (num3 == num4 || num3 == float.PositiveInfinity || num4 == float.NegativeInfinity)
				{
					return;
				}
				float num5 = this.yAxisMaxValue;
				float num6 = this.yAxisMinValue;
				if (this.yMinMaxAutoGrow[1] && num4 > num5)
				{
					this.AutoSetAxisMinMax(true, num4, num3, true, true, num6, num5);
				}
				if (this.yMinMaxAutoGrow[0] && num3 < num6)
				{
					this.AutoSetAxisMinMax(true, num3, num4, false, true, num6, num5);
				}
				if (this.yMinMaxAutoShrink[1] && this.autoShrinkAtPercent > (num4 - num6) / (num5 - num6))
				{
					this.AutoSetAxisMinMax(true, num4, num3, true, false, num6, num5);
				}
				if (this.yMinMaxAutoShrink[0] && this.autoShrinkAtPercent > (num5 - num3) / (num5 - num6))
				{
					this.AutoSetAxisMinMax(true, num3, num4, false, false, num6, num5);
				}
			}
			if (this.xMinMaxAutoGrow[0] || this.xMinMaxAutoGrow[1] || this.xMinMaxAutoShrink[0] || this.xMinMaxAutoShrink[1])
			{
				if (num == num2 || num == float.PositiveInfinity || num2 == float.NegativeInfinity)
				{
					return;
				}
				float num7 = this.xAxisMaxValue;
				float num8 = this.xAxisMinValue;
				if (this.xMinMaxAutoGrow[1] && num2 > num7)
				{
					this.AutoSetAxisMinMax(false, num2, num, true, true, num8, num7);
				}
				if (this.xMinMaxAutoGrow[0] && num < num8)
				{
					this.AutoSetAxisMinMax(false, num, num2, false, true, num8, num7);
				}
				if (this.xMinMaxAutoShrink[1] && this.autoShrinkAtPercent > (num2 - num8) / (num7 - num8))
				{
					this.AutoSetAxisMinMax(false, num2, num, true, false, num8, num7);
				}
				if (this.xMinMaxAutoShrink[0] && this.autoShrinkAtPercent > (num7 - num) / (num7 - num8))
				{
					this.AutoSetAxisMinMax(false, num, num2, false, false, num8, num7);
				}
			}
		}
	}

	private void UpdateGrids()
	{
		if (this.yAxisNumTicksChanged || this.xAxisNumTicksChanged || this.yAxisLengthChanged || this.xAxisLengthChanged || this.AutoCenterYAxisLabelsChanged || this.AutoCenterXAxisLabelsChanged)
		{
			if (this.yAxisNumTicks <= 1)
			{
				this.yAxisNumTicks = 1;
				this.yGridLineLength = 0f;
				if (this.AutoCenterYAxisLabels)
				{
					this.yAxisLabelSpacingY = 0f;
				}
			}
			else
			{
				this.yGridLineLength = this.yAxisLength / (float)(this.yAxisNumTicks - 1);
				if (this.AutoCenterYAxisLabels)
				{
					this.yAxisLabelSpacingY = this.yAxisLength / (float)(this.yAxisNumTicks - 1) / 2f;
				}
			}
			if (this.xAxisNumTicks <= 1)
			{
				this.xAxisNumTicks = 1;
				this.xGridLineLength = 0f;
				if (this.AutoCenterXAxisLabels)
				{
					this.xAxisLabelSpacingX = 0f;
				}
			}
			else
			{
				this.xGridLineLength = this.xAxisLength / (float)(this.xAxisNumTicks - 1);
				if (this.AutoCenterXAxisLabels)
				{
					this.xAxisLabelSpacingX = this.xAxisLength / (float)(this.xAxisNumTicks - 1) / 2f;
				}
			}
			WMG_Grid component = this.horizontalGridLines.GetComponent<WMG_Grid>();
			component.gridNumNodesY = this.yAxisNumTicks;
			component.gridLinkLengthY = this.yGridLineLength;
			component.gridLinkLengthX = this.xAxisLength;
			WMG_Grid component2 = this.verticalGridLines.GetComponent<WMG_Grid>();
			component2.gridNumNodesX = this.xAxisNumTicks;
			component2.gridLinkLengthX = this.xGridLineLength;
			component2.gridLinkLengthY = this.yAxisLength;
		}
	}

	private void UpdateAxes()
	{
		if (this.axisWidthChanged || this.yAxisNumTicksChanged || this.xAxisNumTicksChanged || this.yAxisLengthChanged || this.xAxisLengthChanged || this.yAxisTicksRightChanged || this.yAxisXTickChanged || this.yAxisLinePaddingChanged || this.yAxisArrowsChanged || this.numYAxisLabelsChanged)
		{
			this.SetAxisVisuals(true, this.yAxisLine, ref this.yAxisLinePaddingTot, this.yAxisLinePadding, this.yAxisArrows, this.yAxisLength, this.yAxisNumTicks, this.xAxisNumTicks, this.yAxisXTick, this.yAxisTicks.GetComponent<WMG_Grid>(), this.yGridLineLength, this.yAxisArrowU, this.yAxisArrowD);
		}
		if (this.axisWidthChanged || this.yAxisNumTicksChanged || this.xAxisNumTicksChanged || this.yAxisLengthChanged || this.xAxisLengthChanged || this.xAxisTicksAboveChanged || this.xAxisYTickChanged || this.xAxisLinePaddingChanged || this.xAxisArrowsChanged || this.numXAxisLabelsChanged)
		{
			this.SetAxisVisuals(false, this.xAxisLine, ref this.xAxisLinePaddingTot, this.xAxisLinePadding, this.xAxisArrows, this.xAxisLength, this.xAxisNumTicks, this.yAxisNumTicks, this.xAxisYTick, this.xAxisTicks.GetComponent<WMG_Grid>(), this.xGridLineLength, this.xAxisArrowR, this.xAxisArrowL);
		}
	}

	private void UpdateAxesLabels()
	{
		if (this.orientationTypeChanged || this.graphTypeChanged || this.yAxisTicksRightChanged || this.yAxisLabelSpacingYChanged || this.yAxisLabelSpacingXChanged || this.yAxisNumTicksChanged || this.hideYTickChanged || this.xAxisYTickChanged || this.hideYTicksChanged || this.hideYLabelsChanged || this.yAxisLabelSizeChanged || this.numYAxisLabelsChanged || this.SetYLabelsUsingMaxMinChanged || this.yAxisMaxValueChanged || this.yAxisMinValueChanged || this.numDecimalsYAxisLabelsChanged || this.yAxisLabelsChanged)
		{
			this.SetAxisLabels(true, this.getYAxisLabels(), ref this.yAxisLabels, this.yAxisNumTicks, this.hideYTick, this.xAxisYTick, this.hideYTicks, this.hideYLabels, this.yAxisLabelSize, this.SetYLabelsUsingMaxMin, this.yAxisMaxValue, this.yAxisMinValue, this.numDecimalsYAxisLabels);
		}
		if (this.orientationTypeChanged || this.graphTypeChanged || this.xAxisTicksAboveChanged || this.xAxisLabelSpacingYChanged || this.xAxisLabelSpacingXChanged || this.xAxisNumTicksChanged || this.hideXTickChanged || this.yAxisXTickChanged || this.hideXTicksChanged || this.hideXLabelsChanged || this.xAxisLabelSizeChanged || this.numXAxisLabelsChanged || this.SetXLabelsUsingMaxMinChanged || this.xAxisMaxValueChanged || this.xAxisMinValueChanged || this.numDecimalsXAxisLabelsChanged || this.xAxisLabelsChanged)
		{
			this.SetAxisLabels(false, this.getXAxisLabels(), ref this.xAxisLabels, this.xAxisNumTicks, this.hideXTick, this.yAxisXTick, this.hideXTicks, this.hideXLabels, this.xAxisLabelSize, this.SetXLabelsUsingMaxMin, this.xAxisMaxValue, this.xAxisMinValue, this.numDecimalsXAxisLabels);
		}
	}

	private void SetAxisVisuals(bool isY, GameObject AxisLine, ref float AxisLinePaddingTot, float AxisLinePadding, bool[] AxisArrows, float axisLength, int numTicks, int otherAxisNumTicks, int otherAxisTick, WMG_Grid gridLines, float gridLineLength, GameObject topRightArrow, GameObject bottomLeftArrow)
	{
		AxisLinePaddingTot = 2f * AxisLinePadding;
		float num = 0f;
		if (!AxisArrows[0])
		{
			AxisLinePaddingTot -= AxisLinePadding;
		}
		else
		{
			num += AxisLinePadding / 2f;
		}
		if (!AxisArrows[1])
		{
			AxisLinePaddingTot -= AxisLinePadding;
		}
		else
		{
			num -= AxisLinePadding / 2f;
		}
		float num2;
		if (otherAxisNumTicks == 1)
		{
			num2 = 1f;
		}
		else
		{
			num2 = (float)otherAxisTick / ((float)otherAxisNumTicks - 1f);
		}
		if (isY)
		{
			base.changeSpriteWidth(AxisLine, this.axisWidth);
			base.changeSpriteHeight(AxisLine, Mathf.RoundToInt(axisLength + AxisLinePaddingTot));
			base.changeSpritePositionTo(this.yAxisLine, new Vector3(0f, num + axisLength / 2f, 0f));
			base.changeSpritePositionToX(this.yAxis, num2 * this.xAxisLength);
			if (!this.yAxisTicksRight)
			{
				base.changeSpritePositionToX(this.yAxisTicks, num2 * this.xAxisLength - gridLines.gridLinkLengthX - (float)(this.axisWidth / 2));
			}
			else
			{
				base.changeSpritePositionToX(this.yAxisTicks, num2 * this.xAxisLength + (float)(this.axisWidth / 2));
			}
			gridLines.gridNumNodesY = numTicks;
			gridLines.gridLinkLengthY = gridLineLength;
			gridLines.setActiveColumn(false, 1);
		}
		else
		{
			base.changeSpriteWidth(AxisLine, Mathf.RoundToInt(axisLength + AxisLinePaddingTot));
			base.changeSpriteHeight(AxisLine, this.axisWidth);
			base.changeSpritePositionTo(this.xAxisLine, new Vector3(num + axisLength / 2f, 0f, 0f));
			base.changeSpritePositionToY(this.xAxis, num2 * this.yAxisLength);
			if (!this.xAxisTicksAbove)
			{
				base.changeSpritePositionToY(this.xAxisTicks, num2 * this.yAxisLength - gridLines.gridLinkLengthY - (float)(this.axisWidth / 2));
			}
			else
			{
				base.changeSpritePositionToY(this.xAxisTicks, num2 * this.yAxisLength + (float)(this.axisWidth / 2));
			}
			gridLines.gridNumNodesX = numTicks;
			gridLines.gridLinkLengthX = gridLineLength;
			gridLines.setActiveRow(false, 1);
		}
		base.SetActiveAnchoredSprite(topRightArrow, AxisArrows[0]);
		base.SetActiveAnchoredSprite(bottomLeftArrow, AxisArrows[1]);
	}

	private void SetAxisLabels(bool isY, List<WMG_Node> TickNodes, ref List<string> AxisLabels, int numTicks, bool hideTick, int axisTick, bool hideTicks, bool hideLabels, float labelSize, bool setUsingMaxMin, float axisMax, float axisMin, int numDecimals)
	{
		for (int i = 0; i < numTicks; i++)
		{
			if (AxisLabels.Count <= i)
			{
				AxisLabels.Add(string.Empty);
			}
		}
		for (int j = AxisLabels.Count - 1; j >= 0; j--)
		{
			if (j >= numTicks)
			{
				AxisLabels.RemoveAt(j);
			}
		}
		if (TickNodes == null)
		{
			return;
		}
		for (int k = 0; k < AxisLabels.Count; k++)
		{
			if (k >= TickNodes.Count)
			{
				break;
			}
			if (hideTick && k == axisTick)
			{
				base.SetActive(TickNodes[axisTick].gameObject, false);
			}
			else
			{
				base.SetActive(TickNodes[k].gameObject, !hideLabels);
			}
			if (hideTick && k == axisTick)
			{
				base.SetActive(TickNodes[axisTick].links[0], false);
			}
			else
			{
				base.SetActive(TickNodes[k].links[0], !hideTicks);
			}
			if (isY)
			{
				if (!this.yAxisTicksRight)
				{
					base.changeSpritePivot(TickNodes[k].objectToLabel, WMG_GUI_Functions.WMGpivotTypes.Right);
					base.changeSpritePositionTo(TickNodes[k].objectToLabel, new Vector3(-this.yAxisLabelSpacingX, this.yAxisLabelSpacingY, 0f));
				}
				else
				{
					base.changeSpritePivot(TickNodes[k].objectToLabel, WMG_GUI_Functions.WMGpivotTypes.Left);
					base.changeSpritePositionTo(TickNodes[k].objectToLabel, new Vector3(this.yAxisLabelSpacingX + this.yAxisTicks.GetComponent<WMG_Grid>().gridLinkLengthX, this.yAxisLabelSpacingY, 0f));
				}
			}
			else if (!this.xAxisTicksAbove)
			{
				base.changeSpritePivot(TickNodes[k].objectToLabel, WMG_GUI_Functions.WMGpivotTypes.Center);
				base.changeSpritePositionTo(TickNodes[k].objectToLabel, new Vector3(this.xAxisLabelSpacingX, -this.xAxisLabelSpacingY, 0f));
			}
			else
			{
				base.changeSpritePivot(TickNodes[k].objectToLabel, WMG_GUI_Functions.WMGpivotTypes.Center);
				base.changeSpritePositionTo(TickNodes[k].objectToLabel, new Vector3(this.xAxisLabelSpacingX, this.xAxisLabelSpacingY, 0f));
			}
			TickNodes[k].objectToLabel.transform.localScale = new Vector3(labelSize, labelSize, 1f);
			if (setUsingMaxMin)
			{
				float num = axisMin + (float)k * (axisMax - axisMin) / (float)(TickNodes.Count - 1);
				if (k == 0)
				{
					num = axisMin;
				}
				if (this.graphType == WMG_Axis_Graph.graphTypes.bar_stacked_percent && ((isY && this.orientationType == WMG_Axis_Graph.orientationTypes.vertical) || (!isY && this.orientationType == WMG_Axis_Graph.orientationTypes.horizontal)))
				{
					num = (float)k / ((float)TickNodes.Count - 1f) * 100f;
				}
				float num2 = Mathf.Pow(10f, (float)numDecimals);
				AxisLabels[k] = (Mathf.Round(num * num2) / num2).ToString();
				if (this.graphType == WMG_Axis_Graph.graphTypes.bar_stacked_percent && ((isY && this.orientationType == WMG_Axis_Graph.orientationTypes.vertical) || (!isY && this.orientationType == WMG_Axis_Graph.orientationTypes.horizontal)))
				{
					List<string> list2;
					List<string> list = list2 = AxisLabels;
					int index2;
					int index = index2 = k;
					string str = list2[index2];
					list[index] = str + "%";
				}
			}
			base.changeLabelText(TickNodes[k].objectToLabel, AxisLabels[k]);
		}
	}

	private void UpdateSeriesParentPositions()
	{
		if (this.graphTypeChanged || this.orientationTypeChanged || this.axisWidthChanged || this.barWidthChanged)
		{
			for (int i = 0; i < this.lineSeries.Count; i++)
			{
				if (base.activeInHierarchy(this.lineSeries[i]))
				{
					if (this.graphType != WMG_Axis_Graph.graphTypes.line)
					{
						if (this.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
						{
							base.changeSpritePositionTo(this.lineSeries[i], new Vector3((float)this.axisWidth / 2f, (float)this.axisWidth / 2f, 0f));
						}
						else
						{
							base.changeSpritePositionTo(this.lineSeries[i], new Vector3((float)this.axisWidth / 2f, (float)this.axisWidth / 2f + this.barWidth, 0f));
						}
					}
					else
					{
						base.changeSpritePositionTo(this.lineSeries[i], new Vector3(0f, 0f, 0f));
					}
					if (this.graphType == WMG_Axis_Graph.graphTypes.bar_side)
					{
						if (i > 0)
						{
							if (this.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
							{
								base.changeSpritePositionRelativeToObjByX(this.lineSeries[i], this.lineSeries[i - 1], this.barWidth);
							}
							else
							{
								base.changeSpritePositionRelativeToObjByY(this.lineSeries[i], this.lineSeries[i - 1], this.barWidth);
							}
						}
					}
					else if (i > 0)
					{
						if (this.orientationType == WMG_Axis_Graph.orientationTypes.vertical)
						{
							base.changeSpritePositionRelativeToObjByX(this.lineSeries[i], this.lineSeries[0], 0f);
						}
						else
						{
							base.changeSpritePositionRelativeToObjByY(this.lineSeries[i], this.lineSeries[0], 0f);
						}
					}
				}
			}
		}
	}

	private void UpdateLineSeriesLegends()
	{
		base.SetActive(this.legendParent, this.legendType != WMG_Axis_Graph.legendTypes.None);
		if (this.legendChanged || this.xAxisLengthChanged || this.yAxisLengthChanged)
		{
			if (this.legendPosition == WMG_Axis_Graph.legendPositions.Bottom)
			{
				base.changeSpritePositionTo(this.legendParent, new Vector3(this.xAxisLength / 2f + this.legendParentOffsetX, -this.legendParentOffsetY, 0f));
			}
			else if (this.legendPosition == WMG_Axis_Graph.legendPositions.Top)
			{
				base.changeSpritePositionTo(this.legendParent, new Vector3(this.xAxisLength / 2f + this.legendParentOffsetX, this.yAxisLength + this.legendParentOffsetY, 0f));
			}
			else if (this.legendPosition == WMG_Axis_Graph.legendPositions.Right)
			{
				base.changeSpritePositionTo(this.legendParent, new Vector3(this.xAxisLength + this.legendParentOffsetX, this.yAxisLength / 2f - this.legendParentOffsetY, 0f));
			}
			for (int i = 0; i < this.lineSeries.Count; i++)
			{
				if (base.activeInHierarchy(this.lineSeries[i]))
				{
					WMG_Series component = this.lineSeries[i].GetComponent<WMG_Series>();
					GameObject gameObject = component.getLegendParent();
					base.SetActive(gameObject.GetComponent<WMG_Node>().objectToLabel, !this.hideLegendLabels);
					if (this.legendType == WMG_Axis_Graph.legendTypes.Horizontal)
					{
						base.changeSpritePositionTo(gameObject, new Vector3((float)i * this.legendEntrySpacingX, 0f, 0f));
					}
					else if (this.legendType == WMG_Axis_Graph.legendTypes.Vertical)
					{
						base.changeSpritePositionTo(gameObject, new Vector3(0f, (float)(-(float)i) * this.legendEntrySpacingY, 0f));
					}
				}
			}
		}
	}

	private void UpdateBackground()
	{
		if (this.backgroundPaddingChanged || this.xAxisLengthChanged || this.yAxisLengthChanged)
		{
			base.changeSpriteWidth(this.graphBackground, Mathf.RoundToInt(this.backgroundPaddingLeft + this.backgroundPaddingRight + this.xAxisLength));
			base.changeSpriteHeight(this.graphBackground, Mathf.RoundToInt(this.backgroundPaddingTop + this.backgroundPaddingBottom + this.yAxisLength));
			base.changeSpritePositionToX(this.graphBackground, -this.backgroundPaddingLeft);
			base.changeSpritePositionToY(this.graphBackground, -this.backgroundPaddingBottom);
		}
	}

	private void AutoSetAxisMinMax(bool isY, float val, float val2, bool max, bool grow, float aMin, float aMax)
	{
		int num;
		if (isY)
		{
			num = this.yAxisNumTicks - 1;
		}
		else
		{
			num = this.xAxisNumTicks - 1;
		}
		float num2 = 1f + this.autoGrowAndShrinkByPercent;
		float num3;
		if (max)
		{
			if (grow)
			{
				num3 = num2 * (val - aMin) / (float)num;
			}
			else
			{
				num3 = num2 * (val - val2) / (float)num;
			}
		}
		else if (grow)
		{
			num3 = num2 * (aMax - val) / (float)num;
		}
		else
		{
			num3 = num2 * (val2 - val) / (float)num;
		}
		if (num3 == 0f || aMax <= aMin)
		{
			return;
		}
		float num4 = num3;
		int num5 = 0;
		if (Mathf.Abs(num4) > 1f)
		{
			while (Mathf.Abs(num4) > 10f)
			{
				num5++;
				num4 /= 10f;
			}
		}
		else
		{
			while (Mathf.Abs(num4) < 0.1f)
			{
				num5--;
				num4 *= 10f;
			}
		}
		float num6 = Mathf.Pow(10f, (float)(num5 - 1));
		num4 = num3 - num3 % num6 + num6;
		float num7;
		if (max)
		{
			if (grow)
			{
				num7 = (float)num * num4 + aMin;
			}
			else
			{
				num7 = (float)num * num4 + val2;
			}
		}
		else if (grow)
		{
			num7 = aMax - (float)num * num4;
		}
		else
		{
			num7 = val2 - (float)num * num4;
		}
		if (max)
		{
			if (isY)
			{
				this.yAxisMaxValue = num7;
			}
			else
			{
				this.xAxisMaxValue = num7;
			}
		}
		else if (isY)
		{
			this.yAxisMinValue = num7;
		}
		else
		{
			this.xAxisMinValue = num7;
		}
	}

	public List<float> TotalPointValues
	{
		get
		{
			return this.totalPointValues;
		}
	}

	public List<WMG_Node> getXAxisLabels()
	{
		WMG_Grid component = this.xAxisTicks.GetComponent<WMG_Grid>();
		return component.getRow(0);
	}

	public List<GameObject> getXAxisTicks()
	{
		List<WMG_Node> xaxisLabels = this.getXAxisLabels();
		if (xaxisLabels != null)
		{
			List<GameObject> list = new List<GameObject>();
			foreach (WMG_Node wmg_Node in xaxisLabels)
			{
				list.Add(wmg_Node.links[0]);
			}
			return list;
		}
		return null;
	}

	public List<WMG_Node> getYAxisLabels()
	{
		WMG_Grid component = this.yAxisTicks.GetComponent<WMG_Grid>();
		return component.getColumn(0);
	}

	public List<GameObject> getYAxisTicks()
	{
		List<WMG_Node> yaxisLabels = this.getYAxisLabels();
		if (yaxisLabels != null)
		{
			List<GameObject> list = new List<GameObject>();
			foreach (WMG_Node wmg_Node in yaxisLabels)
			{
				list.Add(wmg_Node.links[0]);
			}
			return list;
		}
		return null;
	}

	public void changeAllLinePivots(WMG_GUI_Functions.WMGpivotTypes newPivot)
	{
		for (int i = 0; i < this.lineSeries.Count; i++)
		{
			if (base.activeInHierarchy(this.lineSeries[i]))
			{
				WMG_Series component = this.lineSeries[i].GetComponent<WMG_Series>();
				List<GameObject> lines = component.getLines();
				for (int j = 0; j < lines.Count; j++)
				{
					base.changeSpritePivot(lines[j], newPivot);
					WMG_Link component2 = lines[j].GetComponent<WMG_Link>();
					component2.Reposition();
				}
			}
		}
	}

	public List<Vector3> getSeriesScaleVectors(bool useLineWidthForX, float x, float y)
	{
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < this.lineSeries.Count; i++)
		{
			if (base.activeInHierarchy(this.lineSeries[i]))
			{
				WMG_Series component = this.lineSeries[i].GetComponent<WMG_Series>();
				if (useLineWidthForX)
				{
					list.Add(new Vector3(component.lineScale, y, 1f));
				}
				else
				{
					list.Add(new Vector3(x, y, 1f));
				}
			}
		}
		return list;
	}

	public void setAxesQuadrant1_2_3_4()
	{
		this.xAxisArrows[0] = true;
		this.xAxisArrows[1] = true;
		this.yAxisArrows[0] = true;
		this.yAxisArrows[1] = true;
		this.hideYTick = true;
		this.hideXTick = true;
		this.xAxisYTick = this.yAxisNumTicks / 2;
		this.yAxisXTick = this.xAxisNumTicks / 2;
		this.yAxisTicksRight = false;
		this.xAxisTicksAbove = false;
	}

	public void setAxesQuadrant1()
	{
		this.xAxisArrows[0] = true;
		this.xAxisArrows[1] = false;
		this.yAxisArrows[0] = true;
		this.yAxisArrows[1] = false;
		this.hideYTick = false;
		this.hideXTick = false;
		this.xAxisYTick = 0;
		this.yAxisXTick = 0;
		this.yAxisTicksRight = false;
		this.xAxisTicksAbove = false;
	}

	public void setAxesQuadrant2()
	{
		this.xAxisArrows[0] = false;
		this.xAxisArrows[1] = true;
		this.yAxisArrows[0] = true;
		this.yAxisArrows[1] = false;
		this.hideYTick = false;
		this.hideXTick = false;
		this.xAxisYTick = 0;
		this.yAxisXTick = this.xAxisNumTicks - 1;
		this.yAxisTicksRight = true;
		this.xAxisTicksAbove = false;
	}

	public void setAxesQuadrant3()
	{
		this.xAxisArrows[0] = false;
		this.xAxisArrows[1] = true;
		this.yAxisArrows[0] = false;
		this.yAxisArrows[1] = true;
		this.hideYTick = false;
		this.hideXTick = false;
		this.xAxisYTick = this.yAxisNumTicks - 1;
		this.yAxisXTick = this.xAxisNumTicks - 1;
		this.yAxisTicksRight = true;
		this.xAxisTicksAbove = true;
	}

	public void setAxesQuadrant4()
	{
		this.xAxisArrows[0] = true;
		this.xAxisArrows[1] = false;
		this.yAxisArrows[0] = false;
		this.yAxisArrows[1] = true;
		this.hideYTick = false;
		this.hideXTick = false;
		this.xAxisYTick = this.yAxisNumTicks - 1;
		this.yAxisXTick = 0;
		this.yAxisTicksRight = false;
		this.xAxisTicksAbove = true;
	}

	public void setAxesQuadrant1_2()
	{
		this.xAxisArrows[0] = true;
		this.xAxisArrows[1] = true;
		this.yAxisArrows[0] = true;
		this.yAxisArrows[1] = false;
		this.hideYTick = true;
		this.hideXTick = false;
		this.xAxisYTick = 0;
		this.yAxisXTick = this.xAxisNumTicks / 2;
		this.yAxisTicksRight = false;
		this.xAxisTicksAbove = false;
	}

	public void setAxesQuadrant3_4()
	{
		this.xAxisArrows[0] = true;
		this.xAxisArrows[1] = true;
		this.yAxisArrows[0] = false;
		this.yAxisArrows[1] = true;
		this.hideYTick = true;
		this.hideXTick = false;
		this.xAxisYTick = this.yAxisNumTicks - 1;
		this.yAxisXTick = this.xAxisNumTicks / 2;
		this.yAxisTicksRight = false;
		this.xAxisTicksAbove = true;
	}

	public void setAxesQuadrant2_3()
	{
		this.xAxisArrows[0] = false;
		this.xAxisArrows[1] = true;
		this.yAxisArrows[0] = true;
		this.yAxisArrows[1] = true;
		this.hideYTick = false;
		this.hideXTick = true;
		this.xAxisYTick = this.yAxisNumTicks / 2;
		this.yAxisXTick = this.xAxisNumTicks - 1;
		this.yAxisTicksRight = true;
		this.xAxisTicksAbove = false;
	}

	public void setAxesQuadrant1_4()
	{
		this.xAxisArrows[0] = true;
		this.xAxisArrows[1] = false;
		this.yAxisArrows[0] = true;
		this.yAxisArrows[1] = true;
		this.hideYTick = false;
		this.hideXTick = true;
		this.xAxisYTick = this.yAxisNumTicks / 2;
		this.yAxisXTick = 0;
		this.yAxisTicksRight = false;
		this.xAxisTicksAbove = false;
	}

	public void animScaleAllAtOnce(bool isPoint, float duration, float delay, EaseType anEaseType, List<Vector3> before, List<Vector3> after)
	{
		for (int i = 0; i < this.lineSeries.Count; i++)
		{
			if (base.activeInHierarchy(this.lineSeries[i]))
			{
				WMG_Series component = this.lineSeries[i].GetComponent<WMG_Series>();
				List<GameObject> list;
				if (isPoint)
				{
					list = component.getPoints();
				}
				else
				{
					list = component.getLines();
				}
				for (int j = 0; j < list.Count; j++)
				{
					Transform transform = list[j].transform;
					transform.localScale = before[i];
					HOTween.To(transform, duration, new TweenParms().Prop("localScale", after[i], false).Ease(anEaseType).Delay(delay));
				}
			}
		}
	}

	public void animScaleBySeries(bool isPoint, float duration, float delay, EaseType anEaseType, List<Vector3> before, List<Vector3> after)
	{
		Sequence sequence = new Sequence();
		float num = duration / (float)this.lineSeries.Count;
		float num2 = delay / (float)this.lineSeries.Count;
		for (int i = 0; i < this.lineSeries.Count; i++)
		{
			if (base.activeInHierarchy(this.lineSeries[i]))
			{
				WMG_Series component = this.lineSeries[i].GetComponent<WMG_Series>();
				List<GameObject> list;
				if (isPoint)
				{
					list = component.getPoints();
				}
				else
				{
					list = component.getLines();
				}
				float p_time = (float)i * num + (float)(i + 1) * num2;
				for (int j = 0; j < list.Count; j++)
				{
					Transform transform = list[j].transform;
					transform.localScale = before[i];
					sequence.Insert(p_time, HOTween.To(transform, num + num2, new TweenParms().Prop("localScale", after[i], false).Ease(anEaseType).Delay(num2)));
				}
			}
		}
		sequence.Play();
	}

	public void animScaleOneByOne(bool isPoint, float duration, float delay, EaseType anEaseType, List<Vector3> before, List<Vector3> after, int loopDir)
	{
		for (int i = 0; i < this.lineSeries.Count; i++)
		{
			if (base.activeInHierarchy(this.lineSeries[i]))
			{
				Sequence sequence = new Sequence();
				WMG_Series component = this.lineSeries[i].GetComponent<WMG_Series>();
				List<GameObject> list;
				if (isPoint)
				{
					list = component.getPoints();
				}
				else
				{
					list = component.getLines();
				}
				float num = duration / (float)list.Count;
				float num2 = delay / (float)list.Count;
				if (loopDir == 0)
				{
					for (int j = 0; j < list.Count; j++)
					{
						Transform transform = list[j].transform;
						transform.localScale = before[i];
						sequence.Append(HOTween.To(transform, num + num2, new TweenParms().Prop("localScale", after[i], false).Ease(anEaseType).Delay(num2)));
					}
				}
				else if (loopDir == 1)
				{
					for (int k = list.Count - 1; k >= 0; k--)
					{
						Transform transform2 = list[k].transform;
						transform2.localScale = before[i];
						sequence.Append(HOTween.To(transform2, num + num2, new TweenParms().Prop("localScale", after[i], false).Ease(anEaseType).Delay(num2)));
					}
				}
				else if (loopDir == 2)
				{
					int num3 = list.Count - 1;
					int num4 = num3 / 2;
					int num5 = -1;
					int num6 = 0;
					bool flag = false;
					bool flag2 = false;
					while (!flag || !flag2)
					{
						if (num4 >= 0 && num4 <= num3)
						{
							Transform transform3 = list[num4].transform;
							transform3.localScale = before[i];
							sequence.Append(HOTween.To(transform3, num + num2, new TweenParms().Prop("localScale", after[i], false).Ease(anEaseType).Delay(num2)));
						}
						num6++;
						num5 *= -1;
						num4 += num5 * num6;
						if (num4 < 0)
						{
							flag = true;
						}
						if (num4 > num3)
						{
							flag2 = true;
						}
					}
				}
				sequence.Play();
			}
		}
	}

	public WMG_Series addSeries()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(this.seriesPrefab) as GameObject;
		base.changeSpriteParent(gameObject, this.seriesParent);
		gameObject.transform.localScale = Vector3.one;
		WMG_Series component = gameObject.GetComponent<WMG_Series>();
		component.theGraph = this;
		component.checkCache();
		component.setCacheFlags(true);
		this.legendChanged = true;
		this.lineSeries.Add(gameObject);
		gameObject.name = "Series" + this.lineSeries.Count;
		this.barWidthChanged = true;
		return gameObject.GetComponent<WMG_Series>();
	}

	public void deleteSeries()
	{
		GameObject gameObject = this.lineSeries[this.lineSeries.Count - 1];
		this.lineSeries.Remove(gameObject);
		WMG_Series component = gameObject.GetComponent<WMG_Series>();
		component.deleteAllNodesFromGraphManager();
		UnityEngine.Object.Destroy(component.getLegendParent());
		UnityEngine.Object.Destroy(gameObject);
		this.barWidthChanged = true;
	}

	public WMG_Axis_Graph.graphTypes graphType;

	public WMG_Axis_Graph.orientationTypes orientationType;

	public WMG_Axis_Graph.axesTypes axesType;

	public List<GameObject> lineSeries;

	public List<UnityEngine.Object> pointPrefabs;

	public List<UnityEngine.Object> linkPrefabs;

	public UnityEngine.Object barPrefab;

	public UnityEngine.Object seriesPrefab;

	public float yAxisMaxValue;

	public float yAxisMinValue;

	public int yAxisNumTicks;

	public float yAxisLength;

	public float xAxisMaxValue;

	public float xAxisMinValue;

	public int xAxisNumTicks;

	public float xAxisLength;

	public bool[] yMinMaxAutoGrow = new bool[2];

	public bool[] yMinMaxAutoShrink = new bool[2];

	public bool[] xMinMaxAutoGrow = new bool[2];

	public bool[] xMinMaxAutoShrink = new bool[2];

	public float autoShrinkAtPercent = 0.6f;

	public float autoGrowAndShrinkByPercent = 0.2f;

	public float barWidth;

	public int axisWidth;

	public bool hideXTicks;

	public bool hideYTicks;

	public bool hideXLabels;

	public bool hideYLabels;

	public List<string> yAxisLabels;

	public List<string> xAxisLabels;

	public bool SetYLabelsUsingMaxMin;

	public int numDecimalsYAxisLabels;

	public bool SetXLabelsUsingMaxMin;

	public int numDecimalsXAxisLabels;

	public bool AutoCenterYAxisLabels;

	public bool AutoCenterXAxisLabels;

	public float yAxisLabelSpacingY;

	public float yAxisLabelSpacingX;

	public float xAxisLabelSpacingY;

	public float xAxisLabelSpacingX;

	public float yAxisLabelSize;

	public float xAxisLabelSize;

	public bool yAxisTicksRight;

	public bool xAxisTicksAbove;

	public bool[] xAxisArrows = new bool[2];

	public float xAxisLinePadding;

	public int xAxisYTick;

	public bool hideYTick;

	public bool[] yAxisArrows = new bool[2];

	public float yAxisLinePadding;

	public int yAxisXTick;

	public bool hideXTick;

	public WMG_Axis_Graph.legendTypes legendType;

	public WMG_Axis_Graph.legendPositions legendPosition;

	public bool hideLegendLabels;

	public float legendEntrySpacingX;

	public float legendEntrySpacingY;

	public float legendParentOffsetX;

	public float legendParentOffsetY;

	public float backgroundPaddingLeft;

	public float backgroundPaddingRight;

	public float backgroundPaddingTop;

	public float backgroundPaddingBottom;

	public GameObject graphBackground;

	public GameObject legendParent;

	public GameObject horizontalGridLines;

	public GameObject yAxisTicks;

	public GameObject verticalGridLines;

	public GameObject xAxisTicks;

	public GameObject yAxisLine;

	public GameObject xAxisLine;

	public GameObject xAxisArrowR;

	public GameObject xAxisArrowL;

	public GameObject yAxisArrowU;

	public GameObject yAxisArrowD;

	public GameObject yAxis;

	public GameObject xAxis;

	public GameObject seriesParent;

	private List<float> totalPointValues = new List<float>();

	private float yGridLineLength;

	private float xGridLineLength;

	private float xAxisLinePaddingTot;

	private float yAxisLinePaddingTot;

	private WMG_Axis_Graph.orientationTypes cachedOrientationType;

	private WMG_Axis_Graph.axesTypes cachedAxesType;

	private WMG_Axis_Graph.graphTypes cachedGraphType;

	private float cachedYAxisMaxValue;

	private float cachedYAxisMinValue;

	private float cachedYAxisLength;

	private int cachedYAxisNumTicks;

	private float cachedXAxisMaxValue;

	private float cachedXAxisMinValue;

	private float cachedXAxisLength;

	private int cachedXAxisNumTicks;

	private bool[] cachedYMinMaxAutoGrow = new bool[2];

	private bool[] cachedYMinMaxAutoShrink = new bool[2];

	private bool[] cachedXMinMaxAutoGrow = new bool[2];

	private bool[] cachedXMinMaxAutoShrink = new bool[2];

	private float cachedAutoShrinkAtPercent;

	private float cachedAutoGrowAndShrinkByPercent;

	private float cachedBarWidth;

	private int cachedAxisWidth;

	private bool cachedHideXTicks;

	private bool cachedHideYTicks;

	private bool cachedHideXLabels;

	private bool cachedHideYLabels;

	private bool cachedSetYLabelsUsingMaxMin;

	private int cachedNumDecimalsYAxisLabels;

	private bool cachedSetXLabelsUsingMaxMin;

	private int cachedNumDecimalsXAxisLabels;

	private float cachedYAxisLabelSize;

	private float cachedXAxisLabelSize;

	private bool[] cachedXAxisArrows = new bool[2];

	private bool[] cachedYAxisArrows = new bool[2];

	private float cachedXAxisLinePadding;

	private float cachedYAxisLinePadding;

	private bool cachedHideYTick;

	private bool cachedHideXTick;

	private List<string> cachedYAxisLabels = new List<string>();

	private List<string> cachedXAxisLabels = new List<string>();

	private bool cachedAutoCenterYAxisLabels;

	private bool cachedAutoCenterXAxisLabels;

	private float cachedYAxisLabelSpacingY;

	private float cachedYAxisLabelSpacingX;

	private float cachedXAxisLabelSpacingY;

	private float cachedXAxisLabelSpacingX;

	private bool cachedYAxisTicksRight;

	private bool cachedXAxisTicksAbove;

	private int cachedXAxisYTick;

	private int cachedYAxisXTick;

	private WMG_Axis_Graph.legendTypes cachedLegendType;

	private WMG_Axis_Graph.legendPositions cachedLegendPosition;

	private bool cachedHideLegendLabels;

	private float cachedLegendEntrySpacingX;

	private float cachedLegendEntrySpacingY;

	private float cachedLegendParentOffsetX;

	private float cachedLegendParentOffsetY;

	private float cachedBackgroundPaddingLeft;

	private float cachedBackgroundPaddingRight;

	private float cachedBackgroundPaddingTop;

	private float cachedBackgroundPaddingBottom;

	private int cachedNumYAxisLabels;

	private int cachedNumXAxisLabels;

	private bool aSeriesPointsChanged;

	private bool orientationTypeChanged;

	private bool axesTypeChanged;

	private bool graphTypeChanged;

	private bool yAxisMaxValueChanged;

	private bool yAxisMinValueChanged;

	private bool yAxisLengthChanged;

	private bool yAxisNumTicksChanged;

	private bool xAxisMaxValueChanged;

	private bool xAxisMinValueChanged;

	private bool xAxisLengthChanged;

	private bool xAxisNumTicksChanged;

	private bool autoGrowShrinkChanged;

	private bool barWidthChanged;

	private bool axisWidthChanged;

	private bool hideXTicksChanged;

	private bool hideYTicksChanged;

	private bool hideXLabelsChanged;

	private bool hideYLabelsChanged;

	private bool SetYLabelsUsingMaxMinChanged;

	private bool numDecimalsYAxisLabelsChanged;

	private bool SetXLabelsUsingMaxMinChanged;

	private bool numDecimalsXAxisLabelsChanged;

	private bool yAxisLabelSizeChanged;

	private bool xAxisLabelSizeChanged;

	private bool xAxisArrowsChanged;

	private bool yAxisArrowsChanged;

	private bool xAxisLinePaddingChanged;

	private bool yAxisLinePaddingChanged;

	private bool hideYTickChanged;

	private bool hideXTickChanged;

	private bool yAxisLabelsChanged;

	private bool xAxisLabelsChanged;

	private bool AutoCenterYAxisLabelsChanged;

	private bool AutoCenterXAxisLabelsChanged;

	private bool yAxisLabelSpacingYChanged;

	private bool yAxisLabelSpacingXChanged;

	private bool xAxisLabelSpacingYChanged;

	private bool xAxisLabelSpacingXChanged;

	private bool yAxisTicksRightChanged;

	private bool xAxisTicksAboveChanged;

	private bool xAxisYTickChanged;

	private bool yAxisXTickChanged;

	private bool legendChanged;

	private bool backgroundPaddingChanged;

	private bool numYAxisLabelsChanged;

	private bool numXAxisLabelsChanged;

	public enum graphTypes
	{
		line,
		bar_side,
		bar_stacked,
		bar_stacked_percent
	}

	public enum orientationTypes
	{
		vertical,
		horizontal
	}

	public enum axesTypes
	{
		MANUAL,
		CENTER,
		AUTO_ORIGIN,
		I,
		II,
		III,
		IV,
		I_II,
		III_IV,
		II_III,
		I_IV
	}

	public enum legendTypes
	{
		None,
		Horizontal,
		Vertical
	}

	public enum legendPositions
	{
		Bottom,
		Right,
		Top
	}
}
