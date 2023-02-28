using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrestrialSpawn : MonoBehaviour
{
	public GameObject terrestrialEnemyPrefab;
	public Transform[] points;

	public GameObject SpawnEnemyTerrestrial()
	{
		int key = Random.Range(0, points.Length);

		GameObject obj = Instantiate(terrestrialEnemyPrefab, points[key].position, points[key].rotation);

		return obj;
	}
}
