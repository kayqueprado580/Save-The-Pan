using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnController : MonoBehaviour
{
	public static SpawnController instance;

	[Header("Manager Platform")]
	public List<GameObject> earlyPlatforms = new List<GameObject>();
	public List<GameObject> endPlatforms = new List<GameObject>();
	public 
	List<GameObject> activePlatforms = new List<GameObject>();
	// public int valChangedPlatforms;
	// private int countTypePlatform;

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

	private GameObject objPlayer, objEnemyTerrestrial, objEnemyFly, objObstacles, objItem, objTree, objCloud, objPlate;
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
	// private bool isModifiablePlatforms;

	[Header("Manager position")]
	private List<GameObject> objectsInstantiated = new List<GameObject>();

	void Awake()
	{
		instance = this;
		ManagerPlatforms();
	}

	void Start()
	{
		objPlayer = GameObject.FindGameObjectWithTag("Player");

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

		objectsInstantiated.Add(objPlayer);
		// isModifiablePlatforms = true;
	}

	void Update()
	{
		ManagerSpawn();
		AppendObjectsTerrestrialActived();
		ManagerObjects();

		Debug.Log("objectsInstantiated-value: " + objectsInstantiated.Count);

		// BETA FEATURES		
		// if(GameController.instance.score >= valChangedPlatforms && isModifiablePlatforms)
		// ManagerPlatforms();
	}

	public void DecreaseTimeRespawn(float valueTimeDecreaseObjs)
	{
		timeRespawnEnemyTerrestrialBase = DecreaseTime(timeRespawnEnemyTerrestrialBase, valueTimeDecreaseObjs, minTimeTerrestrial);
		timeRespawnEnemyFlyBase =  DecreaseTime(timeRespawnEnemyFlyBase, valueTimeDecreaseObjs, minTimeFly);
		timeRespawnObstaclesBase = DecreaseTime(timeRespawnObstaclesBase, valueTimeDecreaseObjs, minTimeObstacles);
	}

	private void ManagerPlatforms()
	{
		AppendPlatforms(earlyPlatforms);
		AppendPlatforms(endPlatforms);
		// BETA FEATURES		
		// if(GameController.instance.score >= valChangedPlatforms)
		// {
		// 	AppendPlatforms(endPlatforms);
		// }

		// isModifiablePlatforms = false;
	}

	private void AppendPlatforms(List<GameObject> plat)
	{
		for(int i = 0; i < plat.Count; i++)
		{
			activePlatforms.Add(plat[i]);
		}
	}

	private void RemovePlatforms(List<GameObject> plat)
	{
		for(int i = 0; i < plat.Count; i++)
		{
			activePlatforms.RemoveAt(i);
		}
	}

	private float DecreaseTime(float timeBase, float valueDecrease, float minValue)
	{
		timeBase = timeBase - valueDecrease;
		if(timeBase < minValue)
		timeBase = minValue;

		return timeBase;
	}

	private void ManagerObjects()
	{

		//Positions Without Platforms
		if(objEnemyFly == null)
		timeRespawnFly -= Time.deltaTime;
		if(objCloud == null)
		timeDecorationCloud -= Time.deltaTime;
		if(objItem == null)
		timeRespawnItens -= Time.deltaTime;

		//Positions In Platforms
		if(objEnemyTerrestrial == null)
		{
			timeRespawnTerrestrial -= Time.deltaTime;
			objectsInstantiated.Remove(objEnemyTerrestrial);
		}
		if(objObstacles == null)
		{
			timeRespawnObstacles -= Time.deltaTime;
			objectsInstantiated.Remove(objObstacles);
		}
		if(objTree == null)
		{
			timeDecorationTree -= Time.deltaTime;
			objectsInstantiated.Remove(objTree);
		}
		if(objPlate == null)
		{
			timeDecorationPlate -= Time.deltaTime;
			objectsInstantiated.Remove(objPlate);
		}

	}

	private void AppendObjectsTerrestrialActived()
	{
		if(objEnemyTerrestrial != null)
		objectsInstantiated.Add(objEnemyTerrestrial);

		if(objObstacles != null)
		objectsInstantiated.Add(objObstacles);

		if(objTree != null)
		objectsInstantiated.Add(objTree);

		if(objPlate != null)
		objectsInstantiated.Add(objPlate);
	}

	private void ManagerSpawn()
	{
		if(timeRespawnTerrestrial < 0)
		SpawnTerrestrial();

		if(timeRespawnFly < 0)
		SpawnFly();
		
		if(timeRespawnObstacles < 0)
		SpawnObstacles();

		if(timeRespawnItens < 0)
		SpawnItem();

		if(timeDecorationTree < 0)
		SpawnDecorationTree();

		if(timeDecorationCloud < 0)
		SpawnDecorationCloud();

		if(timeDecorationPlate < 0)
		SpawnDecorationPlate();
	}

	private void SpawnDecorationCloud()
	{
		objCloud = cloudSpawn.Spawn();
		timeDecorationCloud = timeRespawnDecorationCloudBase;
		Destroy(objCloud, 10f);
	}

	private void SpawnDecorationPlate()
	{
		int posKey = Random.Range(0, platformSpawn.pointsSpawnDecoration.Length);
		Transform positionSpawn = platformSpawn.pointsSpawnDecoration[posKey];

		// positionSpawn = GetPositionForSpawn(posKey, positionSpawn, objTree, false);
		// positionSpawn = GetPositionForSpawn(posKey, positionSpawn, objPlate, false);

		positionSpawn = GetPositionForSpawn(posKey, positionSpawn, false);

		objPlate = plateSpawn.Spawn(positionSpawn);
		objPlate.transform.SetParent(positionSpawn);
		objPlate.transform.position = new Vector3(objPlate.transform.position.x, objPlate.transform.position.y + 0.751f, objPlate.transform.position.z);

		timeDecorationPlate = timeRespawnDecorationPlateBase;
		Destroy(objPlate, 10f);
	}

	private void SpawnDecorationTree()
	{
		int posKey = Random.Range(0, platformSpawn.pointsSpawnDecoration.Length);
		Transform positionSpawn = platformSpawn.pointsSpawnDecoration[posKey];

		// positionSpawn = GetPositionForSpawn(posKey, positionSpawn, objPlate, false);
		// positionSpawn = GetPositionForSpawn(posKey, positionSpawn, objTree, false);

		positionSpawn = GetPositionForSpawn(posKey, positionSpawn, false);

		objTree = treeSpawn.Spawn(positionSpawn);
		objTree.transform.SetParent(positionSpawn);
		objTree.transform.position = new Vector3(objTree.transform.position.x, objTree.transform.position.y + 2f, objTree.transform.position.z);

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

		// positionSpawn = GetPositionForSpawn(posKey, positionSpawn, objEnemyTerrestrial);

		if(!platformSpawn.skipSpawn){

			positionSpawn = GetPositionForSpawn(posKey, positionSpawn);

			objObstacles = obstaclesSpawn.Spawn(positionSpawn);
			objObstacles.transform.SetParent(positionSpawn);

			GameObject highHurdle = GameObject.FindGameObjectWithTag("HighHurdle");

			if(highHurdle != null)
			{
				objObstacles.transform.position = new Vector3(objObstacles.transform.position.x, objObstacles.transform.position.y + 0.851f, objObstacles.transform.position.z);
			}
			else
			{
				objObstacles.transform.position = new Vector3(objObstacles.transform.position.x, objObstacles.transform.position.y + 0.49f, objObstacles.transform.position.z);
			}

		}

		timeRespawnObstacles = timeRespawnObstaclesBase;
	}

	private void SpawnTerrestrial()
	{
		int posKey = Random.Range(0, platformSpawn.nextSpawnPointsPlatform.Length);
		Transform positionSpawn = platformSpawn.nextSpawnPointsPlatform[posKey];

		// positionSpawn = GetPositionForSpawn(posKey, positionSpawn, objObstacles);
		if(!platformSpawn.skipSpawn){

			positionSpawn = GetPositionForSpawn(posKey, positionSpawn);

			objEnemyTerrestrial = terrestrialSpawn.SpawnEnemyTerrestrial(positionSpawn);
			objEnemyTerrestrial.transform.SetParent(positionSpawn);

			objEnemyTerrestrial.transform.position = new Vector3(objEnemyTerrestrial.transform.position.x, objEnemyTerrestrial.transform.position.y + 0.43f, objEnemyTerrestrial.transform.position.z);
		}

		timeRespawnTerrestrial = timeRespawnEnemyTerrestrialBase;
	}

	private void SpawnFly()
	{
		objEnemyFly = flySpawn.Spawn();
		timeRespawnFly = timeRespawnEnemyFlyBase;
		Destroy(objEnemyFly, 20f);
	}

	private Transform GetPositionForSpawn(int key, Transform positionPointSpawn, bool flagNextPlatforms = true)
	{
		// List<Vector2> positions = new List<Vector2>();

		foreach (GameObject obj in objectsInstantiated) {
			// positions.Add(obj.transform.position);

			if(obj.transform.position == positionPointSpawn.position)
			{
				if(flagNextPlatforms)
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
				if(!flagNextPlatforms)
				{
					try
					{
						positionPointSpawn = platformSpawn.pointsSpawnDecoration[key + 1];
					}
					catch
					{
						positionPointSpawn = platformSpawn.pointsSpawnDecoration[key - 1];
					}
				}
			}
		}

		return positionPointSpawn;
	}

	// private Transform GetPositionForSpawn(int key, Transform positionPointSpawn, GameObject objAux, bool flagNextPlatforms = true)
	// {
	// 	if(objAux != null)
	// 	{
	// 		if(objAux.transform.position == positionPointSpawn.position)
	// 		{
	// 			if(flagNextPlatforms)
	// 			{
	// 				try
	// 				{
	// 					positionPointSpawn = platformSpawn.nextSpawnPointsPlatform[key + 1];
	// 				}
	// 				catch
	// 				{
	// 					positionPointSpawn = platformSpawn.nextSpawnPointsPlatform[key - 1];
	// 				}
	// 			}
	// 			if(!flagNextPlatforms)
	// 			{
	// 				try
	// 				{
	// 					positionPointSpawn = platformSpawn.pointsSpawnDecoration[key + 1];
	// 				}
	// 				catch
	// 				{
	// 					positionPointSpawn = platformSpawn.pointsSpawnDecoration[key - 1];
	// 				}
	// 			}
	// 		}
	// 	}
	// 	return positionPointSpawn;
	// }

}
