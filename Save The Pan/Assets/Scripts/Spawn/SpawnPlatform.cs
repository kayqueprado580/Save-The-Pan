using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPlatform : MonoBehaviour
{

	public List<GameObject> platforms = new List<GameObject>();
	public Transform[] nextSpawnPointsPlatform;
	public float eixoY;
	private List<Transform> currentPlatforms = new List<Transform>();
	// private Transform[] nextSpawnPointPlatformAux;
	private Transform player;
	private Transform currentPlatformsPoint;
	private int platformIndex;
	private float offset;


	void Start()
	{
		player = GameObject.FindGameObjectWithTag("Player").transform;
		for(int i = 0; i < platforms.Count; i++)
		{
			Transform p = Instantiate(platforms[i], new Vector2(i * 25, eixoY), transform.rotation).transform;
			currentPlatforms.Add(p);
			offset +=25f;
		}

		currentPlatformsPoint = currentPlatforms[platformIndex].GetComponent<Platform>().endPoint;
		nextSpawnPointsPlatform = currentPlatforms[platformIndex + 1].GetComponent<Platform>().pointsForSpawn;
	}

	void Update()
	{
		Move();
	}

	void Move()
	{
		float distance = player.position.x - currentPlatformsPoint.position.x;
		if(distance >= 1)
		{
			Recycle(currentPlatforms[platformIndex].gameObject);
			platformIndex++;

			if(platformIndex > currentPlatforms.Count - 1)
			{
				platformIndex = 0;
			}

			currentPlatformsPoint = currentPlatforms[platformIndex].GetComponent<Platform>().endPoint;

			try
			{
				nextSpawnPointsPlatform = currentPlatforms[platformIndex + 1].GetComponent<Platform>().pointsForSpawn;
			}
			catch
			{
				nextSpawnPointsPlatform = currentPlatforms[platformIndex].GetComponent<Platform>().pointsForSpawn;
			}
			
		}
	}

	private void Recycle(GameObject platform)
	{
		platform.transform.position = new Vector2(offset, eixoY);
		offset +=25f; 
	}
}
