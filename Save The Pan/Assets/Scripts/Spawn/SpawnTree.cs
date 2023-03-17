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
}
