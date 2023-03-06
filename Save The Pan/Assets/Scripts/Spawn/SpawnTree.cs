using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnTree : MonoBehaviour
{
	[SerializeField] private GameObject tree;

	public GameObject Spawn(Transform pointSpawn)
	{
		GameObject obj = Instantiate(tree, pointSpawn.position, pointSpawn.rotation);
		return obj;
	}
	

	// [SerializeField] private GameObject tree;
	// [SerializeField] private Transform[] pointsForSpawn;
	
	// public GameObject Spawn()
	// {
	// 	int position = Random.Range(0, pointsForSpawn.Length);
	// 	GameObject obj = Instantiate(tree, pointsForSpawn[position].position, pointsForSpawn[position].rotation);

	// 	return obj;
	// }
}
