using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnController : MonoBehaviour
{

	public static SpawnController instance;

	public float timeRespawnEnemy, timeRespawnObstacles;

	private GameObject objEnemy, objObstacles;
	private TerrestrialSpawn terrestrialSpawn;
	private SpawnObstacles obstaclesSpawn;
	private SpawnPlatform platformSpawn;
	private Transform positionPlayer;

	private float timeRespawnEnemyBase, timeRespawnObstaclesBase;

	void Awake()
	{
		instance = this;
	}

	void Start()
	{
		timeRespawnEnemyBase = timeRespawnEnemy;
		timeRespawnObstaclesBase = timeRespawnObstacles;
		terrestrialSpawn = GetComponent<TerrestrialSpawn>();
		obstaclesSpawn = GetComponent<SpawnObstacles>();
		platformSpawn = GetComponent<SpawnPlatform>();
	}

	void Update()
	{
		if(objEnemy == null)
		{
			timeRespawnEnemy -= Time.deltaTime;
		}

		if(objObstacles == null)
		{
			timeRespawnObstacles -= Time.deltaTime;
		}

		if(timeRespawnEnemy < 0)
		{
			SpawnEnemy();
		}
		
		if(timeRespawnObstacles < 0)
		{
			SpawnObstacles();
		}
	}

	private void SpawnObstacles()
	{
		int posKey = Random.Range(0, platformSpawn.nextSpawnPointsPlatform.Length);
		objObstacles = obstaclesSpawn.Spawn(platformSpawn.nextSpawnPointsPlatform[posKey]);
		timeRespawnObstacles = timeRespawnObstaclesBase;
	}

	private void SpawnEnemy()
	{
		int posKey = Random.Range(0, platformSpawn.nextSpawnPointsPlatform.Length);
		objEnemy = terrestrialSpawn.SpawnEnemyTerrestrial(platformSpawn.nextSpawnPointsPlatform[posKey]);
		timeRespawnEnemy = timeRespawnEnemyBase;
	}
}
