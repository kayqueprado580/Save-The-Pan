using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnController : MonoBehaviour
{
	public static SpawnController instance;
	
	// [Header("Time Manager Respawn")]
	public float timeRespawnTerrestrial, timeRespawnFly, timeRespawnObstacles, timeRespawnItens;

	private GameObject objEnemyTerrestrial, objEnemyFly, objObstacles, objItem;
	private TerrestrialSpawn terrestrialSpawn;
	private FlySpawn flySpawn;
	private SpawnObstacles obstaclesSpawn;
	private SpawnPlatform platformSpawn;
	private SpawnItens itensSpawn;

	private float timeRespawnEnemyTerrestrialBase, timeRespawnEnemyFlyBase, timeRespawnObstaclesBase, timeRespawnItensBase;

	void Awake()
	{
		instance = this;
	}

	void Start()
	{
		timeRespawnEnemyTerrestrialBase = timeRespawnTerrestrial;
		timeRespawnEnemyFlyBase = timeRespawnFly;

		timeRespawnObstaclesBase = timeRespawnObstacles;
		timeRespawnItensBase = timeRespawnItens;

		terrestrialSpawn = GetComponent<TerrestrialSpawn>();
		flySpawn = GetComponent<FlySpawn>();
		obstaclesSpawn = GetComponent<SpawnObstacles>();
		platformSpawn = GetComponent<SpawnPlatform>();
		itensSpawn = GetComponent<SpawnItens>();
	}

	void Update()
	{
		VerificationObj();
		ManagerSpawn();
	}

	private void VerificationObj()
	{
		if(objEnemyTerrestrial == null)
		{
			timeRespawnTerrestrial -= Time.deltaTime;
		}

		if(objEnemyFly == null)
		{
			timeRespawnFly -= Time.deltaTime;
		}


		if(objObstacles == null)
		{
			timeRespawnObstacles -= Time.deltaTime;
		}

		if(objItem == null)
		{
			timeRespawnItens -= Time.deltaTime;
		}
	}

	private void ManagerSpawn()
	{
		if(timeRespawnTerrestrial < 0)
		{
			SpawnTerrestrial();
		}

		if(timeRespawnFly < 0)
		{
			SpawnFly();
		}
		
		if(timeRespawnObstacles < 0)
		{
			SpawnObstacles();
		}

		if(timeRespawnItens < 0)
		{
			SpawnItem();
		}
	}

	private void SpawnItem()
	{
		objItem = itensSpawn.Spawn();
		timeRespawnItens = timeRespawnItensBase;
	}

	private void SpawnObstacles()
	{
		int posKey = Random.Range(0, platformSpawn.nextSpawnPointsPlatform.Length);
		objObstacles = obstaclesSpawn.Spawn(platformSpawn.nextSpawnPointsPlatform[posKey]);
		timeRespawnObstacles = timeRespawnObstaclesBase;
	}

	private void SpawnTerrestrial()
	{
		int posKey = Random.Range(0, platformSpawn.nextSpawnPointsPlatform.Length);
		objEnemyTerrestrial = terrestrialSpawn.SpawnEnemyTerrestrial(platformSpawn.nextSpawnPointsPlatform[posKey]);
		timeRespawnTerrestrial = timeRespawnEnemyTerrestrialBase;
	}

	private void SpawnFly()
	{
		objEnemyFly = flySpawn.Spawn();
		timeRespawnFly = timeRespawnEnemyFlyBase;
	}
}
