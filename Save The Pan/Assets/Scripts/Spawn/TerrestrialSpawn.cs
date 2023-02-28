using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrestrialSpawn : MonoBehaviour
{
	public GameObject terrestrialEnemyPrefab;
	
	public GameObject SpawnEnemyTerrestrial(Transform pointSpawn)
	{
		GameObject obj = Instantiate(terrestrialEnemyPrefab, pointSpawn.position, pointSpawn.rotation);
		return obj;
	}


}
