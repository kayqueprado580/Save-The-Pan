using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPlate : MonoBehaviour
{
	[SerializeField] private GameObject plate;
	// [SerializeField] private Transform[] pointsForSpawn;
	
	public GameObject Spawn(Transform pointSpawn)
	{
		GameObject obj = Instantiate(plate, pointSpawn.position, pointSpawn.rotation);
		return obj;
	}
	
}
