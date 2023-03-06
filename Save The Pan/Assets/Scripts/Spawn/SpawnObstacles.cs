using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnObstacles : MonoBehaviour
{
	public List<GameObject> obstaclesPrefab = new List<GameObject>();

	public GameObject Spawn(Transform pointSpawn)
	{
		int key = Random.Range(0, obstaclesPrefab.Count);
		pointSpawn.position = new Vector3(pointSpawn.position.x, pointSpawn.position.y, pointSpawn.position.z);
		GameObject obj = Instantiate(obstaclesPrefab[key], pointSpawn.position, pointSpawn.rotation);
		return obj;
	}

}