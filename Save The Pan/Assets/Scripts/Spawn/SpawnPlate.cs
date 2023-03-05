using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPlate : MonoBehaviour
{
	[SerializeField] private GameObject plate;
	[SerializeField] private Transform[] pointsForSpawn;
	
	public GameObject Spawn()
	{
		int position = Random.Range(0, pointsForSpawn.Length);
		GameObject obj = Instantiate(plate, pointsForSpawn[position].position, pointsForSpawn[position].rotation);

		return obj;
	}
}
