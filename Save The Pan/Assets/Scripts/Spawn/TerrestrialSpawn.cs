using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrestrialSpawn : MonoBehaviour
{
	public GameObject terrestrialEnemyPrefab;
	
	public GameObject SpawnEnemyTerrestrial(Transform pointSpawn)
	{
		pointSpawn.position = new Vector3(pointSpawn.position.x, pointSpawn.position.y + 0.6f, pointSpawn.position.z);
		GameObject obj = Instantiate(terrestrialEnemyPrefab, pointSpawn.position, pointSpawn.rotation);
		return obj;
	}
}
