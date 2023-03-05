using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnCloud : MonoBehaviour
{
	[SerializeField] private GameObject cloud;
	[SerializeField] private Transform[] pointsForSpawn;
	
	public GameObject Spawn()
	{
		int position = Random.Range(0, pointsForSpawn.Length);
		GameObject obj = Instantiate(cloud, pointsForSpawn[position].position, pointsForSpawn[position].rotation);

		return obj;
	}
}
