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
	public float timeRespawnDecoration;

	[Header("Minimum Time Accept")]
	public float minTimeTerrestrial;
	public float minTimeFly;
	public float minTimeObstacles;

	private GameObject objEnemyTerrestrial, objEnemyFly, objObstacles, objItem, objDecoration;
	private TerrestrialSpawn terrestrialSpawn;
	private FlySpawn flySpawn;
	private SpawnObstacles obstaclesSpawn;
	private SpawnPlatform platformSpawn;
	private SpawnItens itensSpawn;
	private SpawnTree decorationSpawn;
	private float timeRespawnEnemyTerrestrialBase, timeRespawnEnemyFlyBase, timeRespawnObstaclesBase, timeRespawnItensBase, timeRespawnDecorationBase;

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
		decorationSpawn = GetComponent<SpawnTree>();

		timeRespawnEnemyTerrestrialBase = timeRespawnTerrestrial;
		timeRespawnEnemyFlyBase = timeRespawnFly;
		timeRespawnObstaclesBase = timeRespawnObstacles;
		timeRespawnItensBase = timeRespawnItens;
		timeRespawnDecorationBase = timeRespawnDecoration;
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

		if(objDecoration == null)
		{
			timeRespawnDecoration -= Time.deltaTime;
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

		if(timeRespawnDecoration < 0)
		{
			SpawnDecoration();
		}
	}

	private void SpawnDecoration()
	{
		objDecoration = decorationSpawn.Spawn();
		timeRespawnDecoration = timeRespawnDecorationBase;
		Destroy(objDecoration, 20f);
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
		timeRespawnObstacles = timeRespawnObstaclesBase;
	}

	private void SpawnTerrestrial()
	{
		int posKey = Random.Range(0, platformSpawn.nextSpawnPointsPlatform.Length);
		Transform positionSpawn = platformSpawn.nextSpawnPointsPlatform[posKey];

		positionSpawn = GetPositionForSpawn(posKey, positionSpawn, objObstacles);

		objEnemyTerrestrial = terrestrialSpawn.SpawnEnemyTerrestrial(positionSpawn);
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
