using System;
using System.Collections.Generic;
using EasyRoads3D;
using UnityEngine;

public class RoadObjectScript : MonoBehaviour
{
	public void OCDCQQQCCQ(List<ODODDQQO> arr, string[] DOODQOQO, string[] OODDQOQO)
	{
		this.OQOQCQOOOQ(base.transform, arr, DOODQOQO, OODDQOQO);
	}

	public void OOOOCCOOOO(MarkerScript markerScript)
	{
		this.ODDODDCCDC = markerScript.transform;
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < this.ODDODDCCDCs.Length; i++)
		{
			if (this.ODDODDCCDCs[i] != markerScript.gameObject)
			{
				list.Add(this.ODDODDCCDCs[i]);
			}
		}
		list.Add(markerScript.gameObject);
		this.ODDODDCCDCs = list.ToArray();
		this.ODDODDCCDC = markerScript.transform;
		this.OOCQCQDOQO.OOODCCQQDD(this.ODDODDCCDC, this.ODDODDCCDCs, markerScript.OODCCQOOOQ, markerScript.OODDCQQOOD, this.OCCQODODOD, out markerScript.ODDODDCCDCs, out markerScript.trperc, this.ODDODDCCDCs);
		this.OCODOOCDCO = -1;
	}

	public void OCOOCQQCOO(MarkerScript markerScript)
	{
		if (markerScript.OODDCQQOOD != markerScript.ODOOQQOO || markerScript.OODDCQQOOD != markerScript.ODOOQQOO)
		{
			this.OOCQCQDOQO.OOODCCQQDD(this.ODDODDCCDC, this.ODDODDCCDCs, markerScript.OODCCQOOOQ, markerScript.OODDCQQOOD, this.OCCQODODOD, out markerScript.ODDODDCCDCs, out markerScript.trperc, this.ODDODDCCDCs);
			markerScript.ODQDOQOO = markerScript.OODCCQOOOQ;
			markerScript.ODOOQQOO = markerScript.OODDCQQOOD;
		}
		if (this.OQQCCDODCO.autoUpdate)
		{
			this.OCOQDDCCDC(this.OQQCCDODCO.geoResolution, false, false);
		}
	}

	public void ResetMaterials(MarkerScript markerScript)
	{
		if (this.OOCQCQDOQO != null)
		{
			this.OOCQCQDOQO.OOODCCQQDD(this.ODDODDCCDC, this.ODDODDCCDCs, markerScript.OODCCQOOOQ, markerScript.OODDCQQOOD, this.OCCQODODOD, out markerScript.ODDODDCCDCs, out markerScript.trperc, this.ODDODDCCDCs);
		}
	}

	public void OQODQCOOQC(MarkerScript markerScript)
	{
		if (markerScript.OODDCQQOOD != markerScript.ODOOQQOO)
		{
			this.OOCQCQDOQO.OOODCCQQDD(this.ODDODDCCDC, this.ODDODDCCDCs, markerScript.OODCCQOOOQ, markerScript.OODDCQQOOD, this.OCCQODODOD, out markerScript.ODDODDCCDCs, out markerScript.trperc, this.ODDODDCCDCs);
			markerScript.ODOOQQOO = markerScript.OODDCQQOOD;
		}
		this.OCOQDDCCDC(this.OQQCCDODCO.geoResolution, false, false);
	}

	private void ODCDDODCQO(string ctrl, MarkerScript markerScript)
	{
		int num = 0;
		foreach (Transform transform in markerScript.ODDODDCCDCs)
		{
			MarkerScript component = transform.GetComponent<MarkerScript>();
			if (ctrl == "rs")
			{
				component.LeftSurrounding(markerScript.rs - markerScript.ODOQQOOO, markerScript.trperc[num]);
			}
			else if (ctrl == "ls")
			{
				component.RightSurrounding(markerScript.ls - markerScript.DODOQQOO, markerScript.trperc[num]);
			}
			else if (ctrl == "ri")
			{
				component.LeftIndent(markerScript.ri - markerScript.OOQOQQOO, markerScript.trperc[num]);
			}
			else if (ctrl == "li")
			{
				component.RightIndent(markerScript.li - markerScript.ODODQQOO, markerScript.trperc[num]);
			}
			else if (ctrl == "rt")
			{
				component.LeftTilting(markerScript.rt - markerScript.ODDQODOO, markerScript.trperc[num]);
			}
			else if (ctrl == "lt")
			{
				component.RightTilting(markerScript.lt - markerScript.ODDOQOQQ, markerScript.trperc[num]);
			}
			else if (ctrl == "floorDepth")
			{
				component.FloorDepth(markerScript.floorDepth - markerScript.oldFloorDepth, markerScript.trperc[num]);
			}
			num++;
		}
	}

	public void ODOQQOCOQO()
	{
		if (this.markers > 1)
		{
			this.OCOQDDCCDC(this.OQQCCDODCO.geoResolution, false, false);
		}
	}

	public void OQOQCQOOOQ(Transform tr, List<ODODDQQO> arr, string[] DOODQOQO, string[] OODDQOQO)
	{
		RoadObjectScript.version = "2.5.6";
		RoadObjectScript.OCDCDOQDOC = (GUISkin)Resources.Load("ER3DSkin", typeof(GUISkin));
		RoadObjectScript.OQQCQOOQCQ = (Texture2D)Resources.Load("ER3DLogo", typeof(Texture2D));
		if (RoadObjectScript.objectStrings == null)
		{
			RoadObjectScript.objectStrings = new string[3];
			RoadObjectScript.objectStrings[0] = "Road Object";
			RoadObjectScript.objectStrings[1] = "River Object";
			RoadObjectScript.objectStrings[2] = "Procedural Mesh Object";
		}
		this.obj = tr;
		this.OOCQCQDOQO = new ODDDQCOOOD();
		this.OQQCCDODCO = this.obj.GetComponent<RoadObjectScript>();
		foreach (object obj in this.obj)
		{
			Transform transform = (Transform)obj;
			if (transform.name == "Markers")
			{
				this.OCCQODODOD = transform;
			}
		}
		RoadObjectScript[] array = (RoadObjectScript[])UnityEngine.Object.FindObjectsOfType(typeof(RoadObjectScript));
		ODDDQCOOOD.terrainList.Clear();
		Terrain[] array2 = (Terrain[])UnityEngine.Object.FindObjectsOfType(typeof(Terrain));
		foreach (Terrain terrain in array2)
		{
			Terrains terrains = new Terrains();
			terrains.terrain = terrain;
			if (!terrain.gameObject.GetComponent<EasyRoads3DTerrainID>())
			{
				EasyRoads3DTerrainID easyRoads3DTerrainID = (EasyRoads3DTerrainID)terrain.gameObject.AddComponent(typeof(EasyRoads3DTerrainID));
				string text = UnityEngine.Random.Range(100000000, 999999999).ToString();
				easyRoads3DTerrainID.terrainid = text;
				terrains.id = text;
			}
			else
			{
				terrains.id = terrain.gameObject.GetComponent<EasyRoads3DTerrainID>().terrainid;
			}
			this.OOCQCQDOQO.OOQODOODCC(terrains);
		}
		ODQOOOQOQO.OOQODOODCC();
		if (this.roadMaterialEdit == null)
		{
			this.roadMaterialEdit = (Material)Resources.Load("materials/roadMaterialEdit", typeof(Material));
		}
		if (this.objectType == 0 && GameObject.Find(base.gameObject.name + "/road") == null)
		{
			GameObject gameObject = new GameObject("road");
			gameObject.transform.parent = base.transform;
		}
		this.OOCQCQDOQO.OOOCDOOQQD(this.obj, RoadObjectScript.OODCQDQQQC, this.OQQCCDODCO.roadWidth, this.surfaceOpacity, out this.OCOCQCQODD, out this.indent, this.applyAnimation, this.waveSize, this.waveHeight);
		this.OOCQCQDOQO.OCQOQOOOCD = this.OCQOQOOOCD;
		this.OOCQCQDOQO.OQDODQCOQQ = this.OQDODQCOQQ;
		this.OOCQCQDOQO.OdQODQOD = this.OdQODQOD + 1;
		this.OOCQCQDOQO.OOQQQDOD = this.OOQQQDOD;
		this.OOCQCQDOQO.OOQQQDODOffset = this.OOQQQDODOffset;
		this.OOCQCQDOQO.OOQQQDODLength = this.OOQQQDODLength;
		this.OOCQCQDOQO.objectType = this.objectType;
		this.OOCQCQDOQO.snapY = this.snapY;
		this.OOCQCQDOQO.terrainRendered = this.ODQDCQQQDO;
		this.OOCQCQDOQO.handleVegetation = this.handleVegetation;
		this.OOCQCQDOQO.raise = this.raise;
		this.OOCQCQDOQO.roadResolution = this.roadResolution;
		this.OOCQCQDOQO.multipleTerrains = this.multipleTerrains;
		this.OOCQCQDOQO.editRestore = this.editRestore;
		this.OOCQCQDOQO.roadMaterialEdit = this.roadMaterialEdit;
		this.OOCQCQDOQO.renderRoad = this.renderRoad;
		this.OOCQCQDOQO.rscrpts = array.Length;
		this.OOCQCQDOQO.blendFlag = this.blendFlag;
		this.OOCQCQDOQO.startBlendDistance = this.startBlendDistance;
		this.OOCQCQDOQO.endBlendDistance = this.endBlendDistance;
		this.OOCQCQDOQO.iOS = this.iOS;
		if (RoadObjectScript.backupLocation == 0)
		{
			OOOQODCODO.backupFolder = "/EasyRoads3D";
		}
		else
		{
			OOOQODCODO.backupFolder = OOOQODCODO.extensionPath + "/Backups";
		}
		this.ODODQOQO = this.OOCQCQDOQO.OCQDDDDCDO();
		this.ODODQOQOInt = this.OOCQCQDOQO.OCODQCOODQ();
		if (this.ODQDCQQQDO)
		{
			this.doRestore = true;
		}
		this.OOCDCCOCQD();
		if (arr != null || RoadObjectScript.ODODQOOQ == null)
		{
			this.OOQQQCODCQ(arr, DOODQOQO, OODDQOQO);
		}
		if (this.doRestore)
		{
			return;
		}
	}

	public void UpdateBackupFolder()
	{
	}

	public void OCQQQOOOOC()
	{
		if ((!this.ODODDDOO || this.objectType == 2) && this.OQOCOQQOCQ != null)
		{
			for (int i = 0; i < this.OQOCOQQOCQ.Length; i++)
			{
				this.OQOCOQQOCQ[i] = false;
				this.ODCQOOQDQO[i] = false;
			}
		}
	}

	public void OQQOODODDC(Vector3 pos)
	{
		if (!this.displayRoad)
		{
			this.displayRoad = true;
			this.OOCQCQDOQO.OODQQOCCOO(this.displayRoad, this.OCCQODODOD);
		}
		pos.y += this.OQQCCDODCO.raiseMarkers;
		if (this.forceY && this.ODOQDQOO != null)
		{
			float num = Vector3.Distance(pos, this.ODOQDQOO.transform.position);
			pos.y = this.ODOQDQOO.transform.position.y + this.yChange * (num / 100f);
		}
		else if (this.forceY && this.markers == 0)
		{
			this.lastY = pos.y;
		}
		GameObject gameObject;
		if (this.ODOQDQOO != null)
		{
			gameObject = (GameObject)UnityEngine.Object.Instantiate(this.ODOQDQOO);
		}
		else
		{
			gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("marker", typeof(GameObject)));
		}
		Transform transform = gameObject.transform;
		transform.position = pos;
		transform.parent = this.OCCQODODOD;
		this.markers++;
		string name;
		if (this.markers < 10)
		{
			name = "Marker000" + this.markers.ToString();
		}
		else if (this.markers < 100)
		{
			name = "Marker00" + this.markers.ToString();
		}
		else
		{
			name = "Marker0" + this.markers.ToString();
		}
		transform.gameObject.name = name;
		MarkerScript component = transform.GetComponent<MarkerScript>();
		component.OCOCQCQODD = false;
		component.objectScript = this.obj.GetComponent<RoadObjectScript>();
		if (this.ODOQDQOO == null)
		{
			component.waterLevel = this.OQQCCDODCO.waterLevel;
			component.floorDepth = this.OQQCCDODCO.floorDepth;
			component.ri = this.OQQCCDODCO.indent;
			component.li = this.OQQCCDODCO.indent;
			component.rs = this.OQQCCDODCO.surrounding;
			component.ls = this.OQQCCDODCO.surrounding;
			component.tension = 0.5f;
			if (this.objectType == 1)
			{
				pos.y -= this.waterLevel;
				transform.position = pos;
			}
		}
		if (this.objectType == 2 && component.surface != null)
		{
			component.surface.gameObject.SetActive(false);
		}
		this.ODOQDQOO = transform.gameObject;
		if (this.markers > 1)
		{
			this.OCOQDDCCDC(this.OQQCCDODCO.geoResolution, false, false);
			if (this.materialType == 0)
			{
				this.OOCQCQDOQO.ODCCDODQOO(this.materialType);
			}
		}
	}

	public void OCOQDDCCDC(float geo, bool renderMode, bool camMode)
	{
		this.OOCQCQDOQO.OQDQCDDCOC.Clear();
		int num = 0;
		foreach (object obj in this.obj)
		{
			Transform transform = (Transform)obj;
			if (transform.name == "Markers")
			{
				foreach (object obj2 in transform)
				{
					Transform transform2 = (Transform)obj2;
					MarkerScript component = transform2.GetComponent<MarkerScript>();
					component.objectScript = this.obj.GetComponent<RoadObjectScript>();
					if (!component.OCOCQCQODD)
					{
						component.OCOCQCQODD = this.OOCQCQDOQO.OODCCDOQQO(transform2);
					}
					ODQOQCDQQC odqoqcdqqc = new ODQOQCDQQC();
					odqoqcdqqc.position = transform2.position;
					odqoqcdqqc.num = this.OOCQCQDOQO.OQDQCDDCOC.Count;
					odqoqcdqqc.object1 = transform2;
					odqoqcdqqc.object2 = component.surface;
					odqoqcdqqc.tension = component.tension;
					odqoqcdqqc.ri = component.ri;
					if (odqoqcdqqc.ri < 1f)
					{
						odqoqcdqqc.ri = 1f;
					}
					odqoqcdqqc.li = component.li;
					if (odqoqcdqqc.li < 1f)
					{
						odqoqcdqqc.li = 1f;
					}
					odqoqcdqqc.rt = component.rt;
					odqoqcdqqc.lt = component.lt;
					odqoqcdqqc.rs = component.rs;
					if (odqoqcdqqc.rs < 1f)
					{
						odqoqcdqqc.rs = 1f;
					}
					odqoqcdqqc.ODQQDQQCDD = component.rs;
					odqoqcdqqc.ls = component.ls;
					if (odqoqcdqqc.ls < 1f)
					{
						odqoqcdqqc.ls = 1f;
					}
					odqoqcdqqc.OCDQCQQQQQ = component.ls;
					odqoqcdqqc.renderFlag = component.bridgeObject;
					odqoqcdqqc.OODOCQCDQQ = component.distHeights;
					odqoqcdqqc.newSegment = component.newSegment;
					odqoqcdqqc.tunnelFlag = component.tunnelFlag;
					odqoqcdqqc.floorDepth = component.floorDepth;
					odqoqcdqqc.waterLevel = this.waterLevel;
					odqoqcdqqc.lockWaterLevel = component.lockWaterLevel;
					odqoqcdqqc.sharpCorner = component.sharpCorner;
					odqoqcdqqc.ODQOOQQDOQ = this.OOCQCQDOQO;
					component.markerNum = num;
					component.distance = "-1";
					component.OOCOCCDQOQ = "-1";
					this.OOCQCQDOQO.OQDQCDDCOC.Add(odqoqcdqqc);
					num++;
				}
			}
		}
		this.distance = "-1";
		this.OOCQCQDOQO.OQODCOCOOO = this.OQQCCDODCO.roadWidth;
		this.OOCQCQDOQO.OOCDQCDQOC(geo, this.obj, this.OQQCCDODCO.OOQDOOQQ, renderMode, camMode, this.objectType);
		if (this.OOCQCQDOQO.leftVecs.Count > 0)
		{
			this.leftVecs = this.OOCQCQDOQO.leftVecs.ToArray();
			this.rightVecs = this.OOCQCQDOQO.rightVecs.ToArray();
		}
	}

	public void StartCam()
	{
		this.OCOQDDCCDC(0.5f, false, true);
	}

	public void OOCDCCOCQD()
	{
		int num = 0;
		foreach (object obj in this.obj)
		{
			Transform transform = (Transform)obj;
			if (transform.name == "Markers")
			{
				num = 1;
				foreach (object obj2 in transform)
				{
					Transform transform2 = (Transform)obj2;
					string name;
					if (num < 10)
					{
						name = "Marker000" + num.ToString();
					}
					else if (num < 100)
					{
						name = "Marker00" + num.ToString();
					}
					else
					{
						name = "Marker0" + num.ToString();
					}
					transform2.name = name;
					this.ODOQDQOO = transform2.gameObject;
					num++;
				}
			}
		}
		this.markers = num - 1;
		this.OCOQDDCCDC(this.OQQCCDODCO.geoResolution, false, false);
	}

	public List<Transform> RebuildObjs()
	{
		RoadObjectScript[] array = (RoadObjectScript[])UnityEngine.Object.FindObjectsOfType(typeof(RoadObjectScript));
		List<Transform> list = new List<Transform>();
		foreach (RoadObjectScript roadObjectScript in array)
		{
			if (roadObjectScript.transform != base.transform)
			{
				list.Add(roadObjectScript.transform);
			}
		}
		return list;
	}

	public void RestoreTerrain1()
	{
		this.OCOQDDCCDC(this.OQQCCDODCO.geoResolution, false, false);
		if (this.OOCQCQDOQO != null)
		{
			this.OOCQCQDOQO.ODDDCQDDDQ();
		}
		this.ODODDDOO = false;
	}

	public void OOCOOQDQQD()
	{
		this.OOCQCQDOQO.OOCOOQDQQD(this.OQQCCDODCO.applySplatmap, this.OQQCCDODCO.splatmapSmoothLevel, this.OQQCCDODCO.renderRoad, this.OQQCCDODCO.tuw, this.OQQCCDODCO.roadResolution, this.OQQCCDODCO.raise, this.OQQCCDODCO.opacity, this.OQQCCDODCO.expand, this.OQQCCDODCO.offsetX, this.OQQCCDODCO.offsetY, this.OQQCCDODCO.beveledRoad, this.OQQCCDODCO.splatmapLayer, this.OQQCCDODCO.OdQODQOD, this.OOQQQDOD, this.OOQQQDODOffset, this.OOQQQDODLength);
	}

	public void OCQQCDOQQQ()
	{
		this.OOCQCQDOQO.OCQQCDOQQQ(this.OQQCCDODCO.renderRoad, this.OQQCCDODCO.tuw, this.OQQCCDODCO.roadResolution, this.OQQCCDODCO.raise, this.OQQCCDODCO.beveledRoad, this.OQQCCDODCO.OdQODQOD, this.OOQQQDOD, this.OOQQQDODOffset, this.OOQQQDODLength);
	}

	public void OOQOCOCODD(Vector3 pos, bool doInsert)
	{
		if (!this.displayRoad)
		{
			this.displayRoad = true;
			this.OOCQCQDOQO.OODQQOCCOO(this.displayRoad, this.OCCQODODOD);
		}
		int num = -1;
		int num2 = -1;
		float num3 = 10000f;
		float num4 = 10000f;
		Vector3 vector = pos;
		ODQOQCDQQC odqoqcdqqc = this.OOCQCQDOQO.OQDQCDDCOC[0];
		ODQOQCDQQC odqoqcdqqc2 = this.OOCQCQDOQO.OQDQCDDCOC[1];
		this.OOCQCQDOQO.ODQOCDQODQ(pos, out num, out num2, out num3, out num4, out odqoqcdqqc, out odqoqcdqqc2, out vector);
		pos = vector;
		if (doInsert && num >= 0 && num2 >= 0)
		{
			if (this.OQQCCDODCO.OOQDOOQQ && num2 == this.OOCQCQDOQO.OQDQCDDCOC.Count - 1)
			{
				this.OQQOODODDC(pos);
			}
			else
			{
				ODQOQCDQQC odqoqcdqqc3 = this.OOCQCQDOQO.OQDQCDDCOC[num2];
				string name = odqoqcdqqc3.object1.name;
				int num5 = num2 + 2;
				for (int i = num2; i < this.OOCQCQDOQO.OQDQCDDCOC.Count - 1; i++)
				{
					odqoqcdqqc3 = this.OOCQCQDOQO.OQDQCDDCOC[i];
					string name2;
					if (num5 < 10)
					{
						name2 = "Marker000" + num5.ToString();
					}
					else if (num5 < 100)
					{
						name2 = "Marker00" + num5.ToString();
					}
					else
					{
						name2 = "Marker0" + num5.ToString();
					}
					odqoqcdqqc3.object1.name = name2;
					num5++;
				}
				odqoqcdqqc3 = this.OOCQCQDOQO.OQDQCDDCOC[num];
				Transform transform = (Transform)UnityEngine.Object.Instantiate(odqoqcdqqc3.object1.transform, pos, odqoqcdqqc3.object1.rotation);
				transform.gameObject.name = name;
				transform.parent = this.OCCQODODOD;
				transform.SetSiblingIndex(num2);
				MarkerScript component = transform.GetComponent<MarkerScript>();
				component.OCOCQCQODD = false;
				float num6 = num3 + num4;
				float num7 = num3 / num6;
				float num8 = odqoqcdqqc.ri - odqoqcdqqc2.ri;
				component.ri = odqoqcdqqc.ri - num8 * num7;
				num8 = odqoqcdqqc.li - odqoqcdqqc2.li;
				component.li = odqoqcdqqc.li - num8 * num7;
				num8 = odqoqcdqqc.rt - odqoqcdqqc2.rt;
				component.rt = odqoqcdqqc.rt - num8 * num7;
				num8 = odqoqcdqqc.lt - odqoqcdqqc2.lt;
				component.lt = odqoqcdqqc.lt - num8 * num7;
				num8 = odqoqcdqqc.rs - odqoqcdqqc2.rs;
				component.rs = odqoqcdqqc.rs - num8 * num7;
				num8 = odqoqcdqqc.ls - odqoqcdqqc2.ls;
				component.ls = odqoqcdqqc.ls - num8 * num7;
				this.OCOQDDCCDC(this.OQQCCDODCO.geoResolution, false, false);
				if (this.materialType == 0)
				{
					this.OOCQCQDOQO.ODCCDODQOO(this.materialType);
				}
				if (this.objectType == 2)
				{
					component.surface.gameObject.SetActive(false);
				}
			}
		}
		this.OOCDCCOCQD();
	}

	public void OOCDOCOCOC()
	{
		UnityEngine.Object.DestroyImmediate(this.OQQCCDODCO.ODDODDCCDC.gameObject);
		this.ODDODDCCDC = null;
		this.OOCDCCOCQD();
	}

	public void ODOQDOCOOC()
	{
		this.OOCQCQDOQO.OQQOQQDOQC(12);
	}

	public List<SideObjectParams> OQDCCCOCOD()
	{
		List<SideObjectParams> list = new List<SideObjectParams>();
		foreach (object obj in this.obj)
		{
			Transform transform = (Transform)obj;
			if (transform.name == "Markers")
			{
				foreach (object obj2 in transform)
				{
					Transform transform2 = (Transform)obj2;
					MarkerScript component = transform2.GetComponent<MarkerScript>();
					list.Add(new SideObjectParams
					{
						ODDGDOOO = component.ODDGDOOO,
						ODDQOODO = component.ODDQOODO,
						ODDQOOO = component.ODDQOOO
					});
				}
			}
		}
		return list;
	}

	public void OCCDDDOCDD()
	{
		List<string> list = new List<string>();
		List<int> list2 = new List<int>();
		List<string> list3 = new List<string>();
		for (int i = 0; i < RoadObjectScript.ODODOQQO.Length; i++)
		{
			if (this.ODODQQOD[i])
			{
				list.Add(RoadObjectScript.ODODQOOQ[i]);
				list3.Add(RoadObjectScript.ODODOQQO[i]);
				list2.Add(i);
			}
		}
		this.ODODDQOO = list.ToArray();
		this.OOQQQOQO = list2.ToArray();
	}

	public void OOQQQCODCQ(List<ODODDQQO> arr, string[] DOODQOQO, string[] OODDQOQO)
	{
		bool flag = false;
		RoadObjectScript.ODODOQQO = DOODQOQO;
		RoadObjectScript.ODODQOOQ = OODDQOQO;
		List<MarkerScript> list = new List<MarkerScript>();
		if (this.obj == null)
		{
			this.OQOQCQOOOQ(base.transform, null, null, null);
		}
		foreach (object obj in this.obj)
		{
			Transform transform = (Transform)obj;
			if (transform.name == "Markers")
			{
				foreach (object obj2 in transform)
				{
					Transform transform2 = (Transform)obj2;
					MarkerScript component = transform2.GetComponent<MarkerScript>();
					component.OQODQQDO.Clear();
					component.ODOQQQDO.Clear();
					component.OQQODQQOO.Clear();
					component.ODDOQQOO.Clear();
					list.Add(component);
				}
			}
		}
		this.mSc = list.ToArray();
		List<bool> list2 = new List<bool>();
		int num = 0;
		int num2 = 0;
		if (this.ODQQQQQO != null)
		{
			if (arr.Count == 0)
			{
				return;
			}
			for (int i = 0; i < RoadObjectScript.ODODOQQO.Length; i++)
			{
				ODODDQQO ododdqqo = arr[i];
				for (int j = 0; j < this.ODQQQQQO.Length; j++)
				{
					if (RoadObjectScript.ODODOQQO[i] == this.ODQQQQQO[j])
					{
						num++;
						if (this.ODODQQOD.Length > j)
						{
							list2.Add(this.ODODQQOD[j]);
						}
						else
						{
							list2.Add(false);
						}
						foreach (MarkerScript markerScript in this.mSc)
						{
							int num3 = -1;
							for (int l = 0; l < markerScript.ODDOOQDO.Length; l++)
							{
								if (ododdqqo.id == markerScript.ODDOOQDO[l])
								{
									num3 = l;
									break;
								}
							}
							if (num3 >= 0)
							{
								markerScript.OQODQQDO.Add(markerScript.ODDOOQDO[num3]);
								markerScript.ODOQQQDO.Add(markerScript.ODDGDOOO[num3]);
								markerScript.OQQODQQOO.Add(markerScript.ODDQOOO[num3]);
								if (ododdqqo.sidewaysDistanceUpdate == 0 || (ododdqqo.sidewaysDistanceUpdate == 2 && markerScript.ODDQOODO[num3] != ododdqqo.oldSidwaysDistance))
								{
									markerScript.ODDOQQOO.Add(markerScript.ODDQOODO[num3]);
								}
								else
								{
									markerScript.ODDOQQOO.Add(ododdqqo.splinePosition);
								}
							}
							else
							{
								markerScript.OQODQQDO.Add(ododdqqo.id);
								markerScript.ODOQQQDO.Add(ododdqqo.markerActive);
								markerScript.OQQODQQOO.Add(true);
								markerScript.ODDOQQOO.Add(ododdqqo.splinePosition);
							}
						}
					}
				}
				if (ododdqqo.sidewaysDistanceUpdate != 0)
				{
				}
				flag = false;
			}
		}
		for (int m = 0; m < RoadObjectScript.ODODOQQO.Length; m++)
		{
			ODODDQQO ododdqqo2 = arr[m];
			bool flag2 = false;
			for (int n = 0; n < this.ODQQQQQO.Length; n++)
			{
				if (RoadObjectScript.ODODOQQO[m] == this.ODQQQQQO[n])
				{
					flag2 = true;
				}
			}
			if (!flag2)
			{
				num2++;
				list2.Add(false);
				foreach (MarkerScript markerScript2 in this.mSc)
				{
					markerScript2.OQODQQDO.Add(ododdqqo2.id);
					markerScript2.ODOQQQDO.Add(ododdqqo2.markerActive);
					markerScript2.OQQODQQOO.Add(true);
					markerScript2.ODDOQQOO.Add(ododdqqo2.splinePosition);
				}
			}
		}
		this.ODODQQOD = list2.ToArray();
		this.ODQQQQQO = new string[RoadObjectScript.ODODOQQO.Length];
		RoadObjectScript.ODODOQQO.CopyTo(this.ODQQQQQO, 0);
		List<int> list3 = new List<int>();
		for (int num5 = 0; num5 < this.ODODQQOD.Length; num5++)
		{
			if (this.ODODQQOD[num5])
			{
				list3.Add(num5);
			}
		}
		this.OOQQQOQO = list3.ToArray();
		foreach (MarkerScript markerScript3 in this.mSc)
		{
			markerScript3.ODDOOQDO = markerScript3.OQODQQDO.ToArray();
			markerScript3.ODDGDOOO = markerScript3.ODOQQQDO.ToArray();
			markerScript3.ODDQOOO = markerScript3.OQQODQQOO.ToArray();
			markerScript3.ODDQOODO = markerScript3.ODDOQQOO.ToArray();
		}
		if (flag)
		{
		}
	}

	public bool CheckWaterHeights()
	{
		if (ODQOOOQOQO.terrain == null)
		{
			return false;
		}
		bool result = true;
		float y = ODQOOOQOQO.terrain.transform.position.y;
		foreach (object obj in this.obj)
		{
			Transform transform = (Transform)obj;
			if (transform.name == "Markers")
			{
				foreach (object obj2 in transform)
				{
					Transform transform2 = (Transform)obj2;
					if (transform2.position.y - y <= 0.1f)
					{
						result = false;
					}
				}
			}
		}
		return result;
	}

	public static string version = string.Empty;

	public int objectType;

	public bool displayRoad = true;

	public float roadWidth = 5f;

	public float indent = 3f;

	public float surrounding = 5f;

	public float raise = 1f;

	public float raiseMarkers = 0.5f;

	public bool OOQDOOQQ;

	public bool renderRoad = true;

	public bool beveledRoad;

	public bool applySplatmap;

	public int splatmapLayer = 4;

	public bool autoUpdate = true;

	public float geoResolution = 5f;

	public int roadResolution = 1;

	public float tuw = 15f;

	public int splatmapSmoothLevel;

	public float opacity = 1f;

	public int expand;

	public int offsetX;

	public int offsetY;

	private Material surfaceMaterial;

	public float surfaceOpacity = 1f;

	public float smoothDistance = 1f;

	public float smoothSurDistance = 3f;

	private bool handleInsertFlag;

	public bool handleVegetation = true;

	public float OQDODQCOQQ = 2f;

	public float OCQOQOOOCD = 1f;

	public int materialType;

	private string[] materialStrings;

	public string uname;

	public string email;

	private MarkerScript[] mSc;

	private bool OQODODCQOD;

	private bool[] OQOCOQQOCQ;

	private bool[] ODCQOOQDQO;

	public string[] OOCCDDOQCQ;

	public string[] ODODQOQO;

	public int[] ODODQOQOInt;

	public int ODCDODOQQO = -1;

	public int OCODOOCDCO = -1;

	public static GUISkin OCDCDOQDOC;

	public static GUISkin OOCQQCOQDD;

	public bool OQODOCDQDD;

	private Vector3 cPos;

	private Vector3 ePos;

	public bool OCOCQCQODD;

	public static Texture2D OQQCQOOQCQ;

	public int markers = 1;

	public ODDDQCOOOD OOCQCQDOQO;

	private GameObject ODOQDQOO;

	public bool ODQDCQQQDO;

	public bool doTerrain;

	private Transform ODDODDCCDC;

	public GameObject[] ODDODDCCDCs;

	private static string OODCQDQQQC;

	public Transform obj;

	private string ODCCCOOCQQ;

	public static string erInit = string.Empty;

	public static Transform OQCOQQOCQD;

	private RoadObjectScript OQQCCDODCO;

	public bool flyby;

	private Vector3 pos;

	private float fl;

	private float oldfl;

	private bool ODQCCCDCCQ;

	private bool ODCCDCQCDQ;

	private bool OCQCDDODQO;

	public Transform OCCQODODOD;

	public int OdQODQOD = 1;

	public float OOQQQDOD;

	public float OOQQQDODOffset;

	public float OOQQQDODLength;

	public bool ODODDDOO;

	public static string[] ODOQDOQO;

	public static string[] ODODOQQO;

	public static string[] ODODQOOQ;

	public int ODQDOOQO;

	public string[] ODQQQQQO;

	public string[] ODODDQOO;

	public bool[] ODODQQOD;

	public int[] OOQQQOQO;

	public int ODOQOOQO;

	public bool forceY;

	public float yChange;

	public float floorDepth = 2f;

	public float waterLevel = 1.5f;

	public bool lockWaterLevel = true;

	public float lastY;

	public string distance = "0";

	public string markerDisplayStr = "Hide Markers";

	public static string[] objectStrings;

	public string objectText = "Road";

	public bool applyAnimation;

	public float waveSize = 1.5f;

	public float waveHeight = 0.15f;

	public bool snapY = true;

	private TextAnchor origAnchor;

	public bool autoODODDQQO;

	public Texture2D roadTexture;

	public Texture2D roadMaterial;

	public string[] OCQODCQOCQ;

	public string[] OQCODCDOQC;

	public int selectedWaterMaterial;

	public int selectedWaterScript;

	private bool doRestore;

	public bool doFlyOver;

	public static GameObject tracer;

	public Camera goCam;

	public float speed = 1f;

	public float offset;

	public bool camInit;

	public GameObject customMesh;

	public static bool disableFreeAlerts = true;

	public bool multipleTerrains;

	public bool editRestore = true;

	public Material roadMaterialEdit;

	public static int backupLocation;

	public string[] backupStrings = new string[]
	{
		"Outside Assets folder path",
		"Inside Assets folder path"
	};

	public Vector3[] leftVecs = new Vector3[0];

	public Vector3[] rightVecs = new Vector3[0];

	public bool applyTangents;

	public bool sosBuild;

	public float splinePos;

	public float camHeight = 3f;

	public Vector3 splinePosV3 = Vector3.zero;

	public bool blendFlag;

	public float startBlendDistance = 5f;

	public float endBlendDistance = 5f;

	public bool iOS;

	public static string extensionPath = string.Empty;
}
