using System;
using UnityEngine;

public class WMG_GUI_Functions : MonoBehaviour
{
	public void SetActive(GameObject obj, bool state)
	{
		obj.SetActive(state);
	}

	public bool activeInHierarchy(GameObject obj)
	{
		return obj.activeInHierarchy;
	}

	public void SetActiveAnchoredSprite(GameObject obj, bool state)
	{
		this.SetActive(obj, state);
	}

	public void changeSpriteColor(GameObject obj, Color aColor)
	{
		UISprite component = obj.GetComponent<UISprite>();
		component.color = aColor;
	}

	public void changeSpriteWidth(GameObject obj, int aWidth)
	{
		UIWidget component = obj.GetComponent<UIWidget>();
		component.width = aWidth;
		NGUITools.UpdateWidgetCollider(obj);
	}

	public void changeSpriteHeight(GameObject obj, int aHeight)
	{
		UIWidget component = obj.GetComponent<UIWidget>();
		component.height = aHeight;
		NGUITools.UpdateWidgetCollider(obj);
	}

	public float getSpriteWidth(GameObject obj)
	{
		UIWidget component = obj.GetComponent<UIWidget>();
		return (float)component.width;
	}

	public float getSpriteHeight(GameObject obj)
	{
		UIWidget component = obj.GetComponent<UIWidget>();
		return (float)component.height;
	}

	public void changeLabelText(GameObject obj, string aText)
	{
		UILabel component = obj.GetComponent<UILabel>();
		component.text = aText;
	}

	public float getSpritePositionX(GameObject obj)
	{
		return obj.transform.localPosition.x;
	}

	public float getSpritePositionY(GameObject obj)
	{
		return obj.transform.localPosition.y;
	}

	public float getSpriteOffsetX(GameObject obj)
	{
		return 0f;
	}

	public float getSpriteFactorX(GameObject obj)
	{
		return 0f;
	}

	public float getSpriteOffsetY(GameObject obj)
	{
		return 0f;
	}

	public float getSpriteFactorY(GameObject obj)
	{
		return 0f;
	}

	public float getSpriteFactorY2(GameObject obj)
	{
		float result = 0f;
		UISprite component = obj.GetComponent<UISprite>();
		if (component.pivot == UIWidget.Pivot.Bottom)
		{
			result = 1f;
		}
		else if (component.pivot == UIWidget.Pivot.BottomLeft)
		{
			result = 1f;
		}
		else if (component.pivot == UIWidget.Pivot.BottomRight)
		{
			result = 1f;
		}
		else if (component.pivot == UIWidget.Pivot.Center)
		{
			result = 0.5f;
		}
		else if (component.pivot == UIWidget.Pivot.Left)
		{
			result = 0.5f;
		}
		else if (component.pivot == UIWidget.Pivot.Right)
		{
			result = 0.5f;
		}
		else if (component.pivot == UIWidget.Pivot.Top)
		{
			result = 0f;
		}
		else if (component.pivot == UIWidget.Pivot.TopLeft)
		{
			result = 0f;
		}
		else if (component.pivot == UIWidget.Pivot.TopRight)
		{
			result = 0f;
		}
		return result;
	}

	public void changeSpritePositionTo(GameObject obj, Vector3 newPos)
	{
		obj.transform.localPosition = new Vector3(newPos.x, newPos.y, newPos.z);
	}

	public void changeSpritePositionToX(GameObject obj, float newPos)
	{
		Vector3 localPosition = obj.transform.localPosition;
		obj.transform.localPosition = new Vector3(newPos, localPosition.y, localPosition.z);
	}

	public void changeSpritePositionToY(GameObject obj, float newPos)
	{
		Vector3 localPosition = obj.transform.localPosition;
		obj.transform.localPosition = new Vector3(localPosition.x, newPos, localPosition.z);
	}

	public void changeSpritePositionRelativeToObjBy(GameObject obj, GameObject relObj, Vector3 changeAmt)
	{
		Vector3 localPosition = relObj.transform.localPosition;
		obj.transform.localPosition = new Vector3(localPosition.x + changeAmt.x, localPosition.y + changeAmt.y, localPosition.z + changeAmt.z);
	}

	public void changeSpritePositionRelativeToObjByX(GameObject obj, GameObject relObj, float changeAmt)
	{
		Vector3 localPosition = relObj.transform.localPosition;
		Vector3 localPosition2 = obj.transform.localPosition;
		obj.transform.localPosition = new Vector3(localPosition.x + changeAmt, localPosition2.y, localPosition2.z);
	}

	public void changeSpritePositionRelativeToObjByY(GameObject obj, GameObject relObj, float changeAmt)
	{
		Vector3 localPosition = relObj.transform.localPosition;
		Vector3 localPosition2 = obj.transform.localPosition;
		obj.transform.localPosition = new Vector3(localPosition2.x, localPosition.y + changeAmt, localPosition2.z);
	}

	public void changeSpritePivot(GameObject obj, WMG_GUI_Functions.WMGpivotTypes theType)
	{
		UIWidget component = obj.GetComponent<UIWidget>();
		if (theType == WMG_GUI_Functions.WMGpivotTypes.Bottom)
		{
			component.pivot = UIWidget.Pivot.Bottom;
		}
		else if (theType == WMG_GUI_Functions.WMGpivotTypes.BottomLeft)
		{
			component.pivot = UIWidget.Pivot.BottomLeft;
		}
		else if (theType == WMG_GUI_Functions.WMGpivotTypes.BottomRight)
		{
			component.pivot = UIWidget.Pivot.BottomRight;
		}
		else if (theType == WMG_GUI_Functions.WMGpivotTypes.Center)
		{
			component.pivot = UIWidget.Pivot.Center;
		}
		else if (theType == WMG_GUI_Functions.WMGpivotTypes.Left)
		{
			component.pivot = UIWidget.Pivot.Left;
		}
		else if (theType == WMG_GUI_Functions.WMGpivotTypes.Right)
		{
			component.pivot = UIWidget.Pivot.Right;
		}
		else if (theType == WMG_GUI_Functions.WMGpivotTypes.Top)
		{
			component.pivot = UIWidget.Pivot.Top;
		}
		else if (theType == WMG_GUI_Functions.WMGpivotTypes.TopLeft)
		{
			component.pivot = UIWidget.Pivot.TopLeft;
		}
		else if (theType == WMG_GUI_Functions.WMGpivotTypes.TopRight)
		{
			component.pivot = UIWidget.Pivot.TopRight;
		}
	}

	public void changeSpriteParent(GameObject child, GameObject parent)
	{
		child.transform.parent = parent.transform;
		child.transform.localPosition = Vector3.zero;
	}

	public void bringSpriteToFront(GameObject obj)
	{
	}

	public void sendSpriteToBack(GameObject obj)
	{
	}

	public string getDropdownSelection(GameObject obj)
	{
		UIPopupList component = obj.GetComponent<UIPopupList>();
		return component.value;
	}

	public void setDropdownSelection(GameObject obj, string newval)
	{
		UIPopupList component = obj.GetComponent<UIPopupList>();
		component.value = newval;
	}

	public void addDropdownItem(GameObject obj, string item)
	{
		UIPopupList component = obj.GetComponent<UIPopupList>();
		component.items.Add(item);
	}

	public void deleteDropdownItem(GameObject obj)
	{
		UIPopupList component = obj.GetComponent<UIPopupList>();
		component.items.RemoveAt(component.items.Count - 1);
	}

	public void setDropdownIndex(GameObject obj, int index)
	{
		UIPopupList component = obj.GetComponent<UIPopupList>();
		component.value = component.items[index];
	}

	public void setButtonColor(Color aColor, GameObject obj)
	{
		UILabel component = obj.GetComponent<UILabel>();
		component.color = aColor;
	}

	public bool getToggle(GameObject obj)
	{
		UIToggle component = obj.GetComponent<UIToggle>();
		return component.value;
	}

	public void setToggle(GameObject obj, bool state)
	{
		UIToggle component = obj.GetComponent<UIToggle>();
		component.value = state;
	}

	public float getSliderVal(GameObject obj)
	{
		UISlider component = obj.GetComponent<UISlider>();
		return component.value;
	}

	public void setSliderVal(GameObject obj, float val)
	{
		UISlider component = obj.GetComponent<UISlider>();
		component.value = val;
	}

	public void showControl(GameObject obj)
	{
		this.SetActive(obj, true);
	}

	public void hideControl(GameObject obj)
	{
		this.SetActive(obj, false);
	}

	public bool getControlVisibility(GameObject obj)
	{
		return this.activeInHierarchy(obj);
	}

	public void unfocusControl(GameObject obj)
	{
	}

	public bool isDaikon()
	{
		return false;
	}

	public enum WMGpivotTypes
	{
		Bottom,
		BottomLeft,
		BottomRight,
		Center,
		Left,
		Right,
		Top,
		TopLeft,
		TopRight
	}
}
