using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrestrialSpawn : MonoBehaviour
{
	public GameObject terrestrialEnemyPrefab;
	public List<Transform> points = new List<Transform>();
	private GameObject currentObj;

	void Start()
	{
		CreateObject();
	}

	public void Spawn()
	{
		if(currentObj == null)
		{
			CreateObject();
		}
	}

	private void CreateObject()
	{
		int pos = Random.Range(0, points.Count);

		GameObject obj = Instantiate(terrestrialEnemyPrefab, points[pos].position, points[pos].rotation);

		currentObj = obj;
	}
}
