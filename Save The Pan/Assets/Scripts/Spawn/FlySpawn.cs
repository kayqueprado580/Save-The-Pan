using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlySpawn : MonoBehaviour
{
	public List<GameObject> enemiesList = new List<GameObject>();
	private float timeCount;
	public float spawnTime;

	void Update()
	{
		timeCount += Time.deltaTime;
		if(timeCount >= spawnTime)
		{
			SpawnEnemy();
			timeCount = 0f;
		}
	}

	private void SpawnEnemy()
	{
		Instantiate(enemiesList[Random.Range(0,enemiesList.Count)], transform.position + new Vector3(0, Random.Range(-0.5f,2.5f), 0), transform.rotation);
	}
}
