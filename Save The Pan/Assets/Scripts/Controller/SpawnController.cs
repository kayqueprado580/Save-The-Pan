using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnController : MonoBehaviour
{
	public static SpawnController instance;

	[Header("Manager Time For Spawns")]
	public float timeRespawnTerrestrial;
	public float timeRespawnFly;
	public float timeRespawnObstacles; 
	public float timeRespawnItens;
	public float timeDecorationTree;
	public float timeDecorationCloud;
	public float timeDecorationPlate;

	[Header("Minimum Time Accept")]
	public float minTimeTerrestrial;
	public float minTimeFly;
	public float minTimeObstacles;

	private GameObject objEnemyTerrestrial, objEnemyFly, objObstacles, objItem, objTree, objCloud, objPlate;
	private TerrestrialSpawn terrestrialSpawn;
	private FlySpawn flySpawn;
	private SpawnObstacles obstaclesSpawn;
	private SpawnPlatform platformSpawn;
	private SpawnItens itensSpawn;
	private SpawnTree treeSpawn;
	private SpawnCloud cloudSpawn;
	private SpawnPlate plateSpawn;
	private float timeRespawnEnemyTerrestrialBase, timeRespawnEnemyFlyBase, 
	timeRespawnObstaclesBase, timeRespawnItensBase, 
	timeRespawnDecorationTreeBase, timeRespawnDecorationCloudBase, timeRespawnDecorationPlateBase;

	void Awake()
	{
		instance = this;
	}

	void Start()
	{
		terrestrialSpawn = GetComponent<TerrestrialSpawn>();
		flySpawn = GetComponent<FlySpawn>();
		obstaclesSpawn = GetComponent<SpawnObstacles>();
		platformSpawn = GetComponent<SpawnPlatform>();
		itensSpawn = GetComponent<SpawnItens>();
		treeSpawn = GetComponent<SpawnTree>();
		cloudSpawn = GetComponent<SpawnCloud>();
		plateSpawn = GetComponent<SpawnPlate>();

		timeRespawnEnemyTerrestrialBase = timeRespawnTerrestrial;
		timeRespawnEnemyFlyBase = timeRespawnFly;
		timeRespawnObstaclesBase = timeRespawnObstacles;
		timeRespawnItensBase = timeRespawnItens;
		timeRespawnDecorationTreeBase = timeDecorationTree;
		timeRespawnDecorationCloudBase = timeDecorationCloud;
		timeRespawnDecorationPlateBase = timeDecorationPlate;
	}

	void Update()
	{
		VerificationObj();
		ManagerSpawn();
	}

	public void DecreaseTimeRespawn(float valueTimeDecreaseObjs)
	{
		timeRespawnEnemyTerrestrialBase = DecreaseTime(timeRespawnEnemyTerrestrialBase, valueTimeDecreaseObjs, minTimeTerrestrial);
		timeRespawnEnemyFlyBase =  DecreaseTime(timeRespawnEnemyFlyBase, valueTimeDecreaseObjs, minTimeFly);
		timeRespawnObstaclesBase = DecreaseTime(timeRespawnObstaclesBase, valueTimeDecreaseObjs, minTimeObstacles);
	}

	private float DecreaseTime(float timeBase, float valueDecrease, float minValue)
	{
		timeBase = timeBase - valueDecrease;
		if(timeBase < minValue)
		timeBase = minValue;

		return timeBase;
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

		if(objTree == null)
		{
			timeDecorationTree -= Time.deltaTime;
		}

		if(objCloud == null)
		{
			timeDecorationCloud -= Time.deltaTime;
		}

		if(objPlate == null)
		{
			timeDecorationPlate -= Time.deltaTime;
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

		if(timeDecorationTree < 0)
		{
			SpawnDecorationTree();
		}

		if(timeDecorationCloud < 0)
		{
			SpawnDecorationCloud();
		}

		if(timeDecorationPlate < 0)
		{
			SpawnDecorationPlate();
		}
	}

	private void SpawnDecorationPlate()
	{
		objPlate = plateSpawn.Spawn();
		timeDecorationPlate = timeRespawnDecorationPlateBase;
		Destroy(objPlate, 10f);
	}

	private void SpawnDecorationCloud()
	{
		objCloud = cloudSpawn.Spawn();
		timeDecorationCloud = timeRespawnDecorationCloudBase;
		Destroy(objCloud, 10f);
	}

	private void SpawnDecorationTree()
	{
		objTree = treeSpawn.Spawn();
		timeDecorationTree = timeRespawnDecorationTreeBase;
		Destroy(objTree, 10f);
	}

	private void SpawnItem()
	{
		objItem = itensSpawn.Spawn();
		timeRespawnItens = timeRespawnItensBase;
		Destroy(objItem, 20f);
	}

	private void SpawnObstacles()
	{
		int posKey = Random.Range(0, platformSpawn.nextSpawnPointsPlatform.Length);
		Transform positionSpawn = platformSpawn.nextSpawnPointsPlatform[posKey];

		positionSpawn = GetPositionForSpawn(posKey, positionSpawn, objEnemyTerrestrial);

		objObstacles = obstaclesSpawn.Spawn(positionSpawn);
		objObstacles.transform.SetParent(positionSpawn);
		
		timeRespawnObstacles = timeRespawnObstaclesBase;
	}

	private void SpawnTerrestrial()
	{
		int posKey = Random.Range(0, platformSpawn.nextSpawnPointsPlatform.Length);
		Transform positionSpawn = platformSpawn.nextSpawnPointsPlatform[posKey];

		positionSpawn = GetPositionForSpawn(posKey, positionSpawn, objObstacles);

		objEnemyTerrestrial = terrestrialSpawn.SpawnEnemyTerrestrial(positionSpawn);
		objEnemyTerrestrial.transform.SetParent(positionSpawn);
		timeRespawnTerrestrial = timeRespawnEnemyTerrestrialBase;
	}

	private void SpawnFly()
	{
		objEnemyFly = flySpawn.Spawn();
		timeRespawnFly = timeRespawnEnemyFlyBase;
		Destroy(objEnemyFly, 20f);
	}

	private Transform GetPositionForSpawn(int key, Transform positionPointSpawn, GameObject objAux)
	{
		if(objAux != null)
		{
			if(objAux.transform.position == positionPointSpawn.position)
			{
				try
				{
					positionPointSpawn = platformSpawn.nextSpawnPointsPlatform[key + 1];
				}
				catch
				{
					positionPointSpawn = platformSpawn.nextSpawnPointsPlatform[key - 1];
				}
			}
		}
		return positionPointSpawn;
	}
}
