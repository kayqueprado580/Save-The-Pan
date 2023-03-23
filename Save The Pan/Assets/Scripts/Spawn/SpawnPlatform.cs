using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPlatform : MonoBehaviour
{

	public Transform[] nextSpawnPointsPlatform;
	public Transform[] pointsSpawnDecoration;
	public float eixoY;
	public bool skipSpawn;
	private List<Transform> currentPlatforms = new List<Transform>();
	private Transform player;
	private Transform currentPlatformsPoint;
	private int platformIndex;
	private float offset;
	private List<GameObject> platforms = new List<GameObject>();
	// private bool isChangedPlatforms;

	void Start()
	{
		platforms = PlatformController.instance.earlyPlatforms;
		player = GameObject.FindGameObjectWithTag("Player").transform;

		AppendPlatforms(platforms);
		offset += 27;

		currentPlatformsPoint = currentPlatforms[platformIndex].GetComponent<Platform>().endPoint;
		pointsSpawnDecoration = currentPlatforms[platformIndex + 1].GetComponent<Platform>().pointsForSpawnDecoration;
		nextSpawnPointsPlatform = currentPlatforms[platformIndex + 1].GetComponent<Platform>().pointsForSpawn;
	}

	void Update()
	{
		Move();

		//	FEATURE
		// if(PlatformController.instance.isModifiablePlatforms)
		// {
		// 	platforms = PlatformController.instance.endPlatforms;
		// 	AppendPlatforms(platforms, false);
		// 	PlatformController.instance.isModifiablePlatforms = false;
		// 	isChangedPlatforms = true;
		// }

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

			SetupPoints();
			currentPlatformsPoint = currentPlatforms[platformIndex].GetComponent<Platform>().endPoint;
		}
	}

	private void SetupPoints()
	{
		try
		{
			skipSpawn = false;
			nextSpawnPointsPlatform = currentPlatforms[platformIndex + 1].GetComponent<Platform>().pointsForSpawn;
			pointsSpawnDecoration = currentPlatforms[platformIndex + 1].GetComponent<Platform>().pointsForSpawnDecoration;
		}
		catch
		{
			skipSpawn = true;
			nextSpawnPointsPlatform = currentPlatforms[platformIndex].GetComponent<Platform>().pointsForSpawn;
			pointsSpawnDecoration = currentPlatforms[platformIndex].GetComponent<Platform>().pointsForSpawnDecoration;
		}
	}

	private void AppendPlatforms(List<GameObject> platforms, bool flag = true)
	{
		PlatformController.instance.AddPlatformsList(platforms);
		
		for(int i = 0; i < platforms.Count; i++)
		{
			Vector2 position = new Vector2(i * 26, eixoY);
			if(!flag)
			position = new Vector2(offset, eixoY);

			Transform p = Instantiate(platforms[i], position, transform.rotation).transform;
			currentPlatforms.Add(p);	
		}
	}

	private void Recycle(GameObject platform)
	{
		platform.transform.position = new Vector2(offset, eixoY);
		offset += 28;
	}
}
