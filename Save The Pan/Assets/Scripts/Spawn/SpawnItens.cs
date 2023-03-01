using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnItens : MonoBehaviour
{
	[SerializeField] private GameObject[] itensPrefabs;
	[SerializeField] private Transform[] pointsForSpawn;
	private GameObject itemPrefab;
	private Transform spawnPoint;

	public GameObject Spawn()
	{
		int key =  Random.Range(1, 5);

		if(key > 1)
		itemPrefab = itensPrefabs[0];
		if(key == 1)
		itemPrefab = itensPrefabs[1];

		int position = Random.Range(0, pointsForSpawn.Length);
		spawnPoint = pointsForSpawn[position];

		GameObject obj = Instantiate(itemPrefab, spawnPoint.position, spawnPoint.rotation);

		return obj;
	}

}
