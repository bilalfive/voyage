using System;
using UnityEngine;

[ExecuteInEditMode]
public class ForestAroundRoad : MonoBehaviour
{
	private void Start()
	{
		this.road = (ExiRoad)GameObject.Find("Road1").GetComponent(typeof(ExiRoad));
	}

	private void Update()
	{
		if (this.TreesCreated != this.Trees)
		{
			if (this.Trees)
			{
				this.TreesCreated = true;
				this.CreateTrees();
			}
			else
			{
				this.TreesCreated = false;
				this.DeleteTrees();
			}
		}
	}

	private void CreateTrees()
	{
		int num = 0;
		int num2 = Mathf.RoundToInt((float)(this.TreeCount / this.road.Navs.Length));
		Transform transform = GameObject.Find("AllTrees").transform;
		UnityEngine.Debug.Log("CreateTrees. treesPerNav = " + num2);
		for (int i = 0; i < this.road.Navs.Length; i++)
		{
			Vector3 position = this.road.Navs[i].position;
			for (int j = 0; j < num2; j++)
			{
				Vector3 vector = new Vector3(position.x + (float)UnityEngine.Random.Range(-this.maxRange, this.maxRange), position.y, position.z + (float)UnityEngine.Random.Range(-this.maxRange, this.maxRange));
				int num3 = UnityEngine.Random.Range(0, this.TreeExamples.Length);
				Ray ray = new Ray(vector + Vector3.up * 20f, Vector3.down);
				RaycastHit raycastHit;
				if (Physics.Raycast(ray, out raycastHit, 50f) && raycastHit.collider.gameObject.tag == "TreeSurface")
				{
					Transform transform2 = (Transform)UnityEngine.Object.Instantiate(this.TreeExamples[num3], vector, Quaternion.Euler(0f, 0f, 0f));
					transform2.gameObject.name = "Tree" + num.ToString();
					transform2.parent = transform;
					num++;
					transform2.transform.position = new Vector3(raycastHit.point.x, raycastHit.point.y + 0.02f, raycastHit.point.z);
				}
			}
		}
	}

	private void DeleteTrees()
	{
		for (int i = 0; i < this.TreeCount; i++)
		{
			if (GameObject.Find("Tree" + i.ToString()))
			{
				UnityEngine.Object.DestroyImmediate(GameObject.Find("Tree" + i.ToString()));
			}
		}
	}

	public Transform[] TreeExamples;

	public float minRadius;

	public float maxRadius;

	private ExiRoad road;

	public bool Trees;

	public bool TreesCreated;

	public int TreeCount;

	public int maxRange = 100;
}
