using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnObstacles : MonoBehaviour
{
	public List<GameObject> obstaclesPrefab = new List<GameObject>();

	public GameObject Spawn(Transform pointSpawn)
	{
		int key = Random.Range(0, obstaclesPrefab.Count);

		if(key == 0)
		pointSpawn.position = new Vector3(pointSpawn.position.x, pointSpawn.position.y + 0.7f, pointSpawn.position.z);
		else
		pointSpawn.position = new Vector3(pointSpawn.position.x, pointSpawn.position.y + 0.6f, pointSpawn.position.z);
		
		GameObject obj = Instantiate(obstaclesPrefab[key], pointSpawn.position, pointSpawn.rotation);
		return obj;
	}

}
