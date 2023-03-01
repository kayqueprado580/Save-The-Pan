using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnObstacles : MonoBehaviour
{
	public List<GameObject> obstaclesPrefab = new List<GameObject>();
	// public List<Transform> points = new List<Transform>();
	// private GameObject currentObstacles;

	// void Start()
	// {
	// 	CreateObstacles();
	// }

	// public void Spawn()
	// {
	// 	if(currentObstacles == null)
	// 	{
	// 		CreateObstacles();
	// 	}
	// }

	// private void CreateObstacles()
	// {
	// 	int pos = Random.Range(0, points.Count);
		

	// 	GameObject objObstacles = Instantiate(obstaclesPrefab[key], points[pos].position, points[pos].rotation);

	// 	currentObstacles = objObstacles;
	// }

	public GameObject Spawn(Transform pointSpawn)
	{
		int key = Random.Range(0, obstaclesPrefab.Count);
		GameObject obj = Instantiate(obstaclesPrefab[key], pointSpawn.position, pointSpawn.rotation);
		return obj;
	}

}
