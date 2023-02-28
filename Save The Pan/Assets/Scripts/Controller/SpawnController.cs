using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnController : MonoBehaviour
{

	public static SpawnController instance;

	public float timeRespawnEnemy;
	private float timeRespawnEnemyBase;

	private GameObject objEnemy;
	private TerrestrialSpawn terrestrialSpawn;
	private SpawnPlatform platformSpawn;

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
		terrestrialSpawn.points = platformSpawn.currentSpawnPointsPlatform;

		if(objEnemy == null)
		timeRespawnEnemy -= Time.deltaTime;
		
		if(timeRespawnEnemy < 0)
		SpawnEnemy();
		
	}


	private void SpawnEnemy()
	{
		objEnemy = terrestrialSpawn.SpawnEnemyTerrestrial();
		timeRespawnEnemy = timeRespawnEnemyBase;
	}
}
