using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnController : MonoBehaviour
{

	public static SpawnController instance;

	public float timeRespawnEnemy;

	private GameObject objEnemy;
	private TerrestrialSpawn terrestrialSpawn;
	private SpawnPlatform platformSpawn;
	private Transform positionPlayer;

	private float timeRespawnEnemyBase;

	void Awake()
	{
		instance = this;
	}

	void Start()
	{
		timeRespawnEnemyBase = timeRespawnEnemy;
		terrestrialSpawn = GetComponent<TerrestrialSpawn>();
		platformSpawn = GetComponent<SpawnPlatform>();

	}

	void Update()
	{
		if(objEnemy == null)
		{
			timeRespawnEnemy -= Time.deltaTime;
		}

		if(timeRespawnEnemy < 0)
		{
			SpawnEnemy();
		}
		
	}

	private void SpawnEnemy()
	{
		int posKey = Random.Range(0, platformSpawn.nextSpawnPointsPlatform.Length);
		objEnemy = terrestrialSpawn.SpawnEnemyTerrestrial(platformSpawn.nextSpawnPointsPlatform[posKey]);
		timeRespawnEnemy = timeRespawnEnemyBase;
	}
}
