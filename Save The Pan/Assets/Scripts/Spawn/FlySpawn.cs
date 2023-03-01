using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlySpawn : MonoBehaviour
{
	[SerializeField] private GameObject flyEnemyPrefab;
	[SerializeField] private Transform[] pointsForSpawn;
	
	public GameObject Spawn()
	{
		int position = Random.Range(0, pointsForSpawn.Length);
		GameObject obj = Instantiate(flyEnemyPrefab, pointsForSpawn[position].position, pointsForSpawn[position].rotation);

		return obj;
	}
}
