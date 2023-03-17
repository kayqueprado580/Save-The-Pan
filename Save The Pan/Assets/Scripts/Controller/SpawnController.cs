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
	// private bool isModifiablePlatforms;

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

	private GameObject objPlayer, objEnemyTerrestrial, objEnemyFly, objObstacles, objHigh, objSpike, objItem, objTree, objCloud, objPlate;
	private Transform playerTransform;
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
		playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();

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
		TriggerTimerSpawn();
		AppendObjectsActivedScene();
		ManagerTimerObjects();

		// Debug.Log("Objetos Instanciados Terrestres: " + objectsInstantiated.Count);

		// foreach (GameObject obj in objectsInstantiated)
		// {
		// 	Debug.Log("OBJ INSTANCIADO: " + obj.name + "\n");
		// }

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

	public void RemoveObjectsInScene(GameObject obj)
	{
		int val = GetPositionInListObjects(obj);
		if(val != -1)
		{
			objectsInstantiated.RemoveAt(val);
		}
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

	private void ManagerTimerObjects()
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
		timeRespawnTerrestrial -= Time.deltaTime;
		if(objObstacles == null)
		timeRespawnObstacles -= Time.deltaTime;
		if(objTree == null)
		timeDecorationTree -= Time.deltaTime;
		if(objPlate == null)
		timeDecorationPlate -= Time.deltaTime;
	}

	private void AppendObjectsActivedScene()
	{
		if(objEnemyTerrestrial != null)
		{
			bool isExists = SearchGameObjectInSceneActivaded(objEnemyTerrestrial);
			if (!isExists)
			objectsInstantiated.Add(objEnemyTerrestrial);	
		}

		if(objHigh != null)
		{
			bool isExists = SearchGameObjectInSceneActivaded(objHigh);
			if (!isExists)
			objectsInstantiated.Add(objHigh);	
		}

		if(objSpike != null)
		{
			bool isExists = SearchGameObjectInSceneActivaded(objSpike);
			if (!isExists)
			objectsInstantiated.Add(objSpike);	
		}

		if(objTree != null)
		{
			bool isExists = SearchGameObjectInSceneActivaded(objTree);
			if (!isExists)
			objectsInstantiated.Add(objTree);	
		}

		if(objPlate != null)
		{
			bool isExists = SearchGameObjectInSceneActivaded(objPlate);
			if (!isExists)
			objectsInstantiated.Add(objPlate);
		}
	}

	private void TriggerTimerSpawn()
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

		DestroyByDistance(playerTransform, objCloud);		
	}

	private void SpawnDecorationPlate()
	{
		int posKey = Random.Range(0, platformSpawn.pointsSpawnDecoration.Length);
		Transform positionSpawn = platformSpawn.pointsSpawnDecoration[posKey];

		positionSpawn = GetPositionForSpawn(posKey, positionSpawn, false);

		objPlate = plateSpawn.Spawn(positionSpawn);
		objPlate.transform.SetParent(positionSpawn);
		objPlate.transform.position = new Vector3(objPlate.transform.position.x, objPlate.transform.position.y + 0.751f, objPlate.transform.position.z);

		timeDecorationPlate = timeRespawnDecorationPlateBase;

		DestroyByDistance(playerTransform, objPlate);
	}

	private void SpawnDecorationTree()
	{
		int posKey = Random.Range(0, platformSpawn.pointsSpawnDecoration.Length);
		Transform positionSpawn = platformSpawn.pointsSpawnDecoration[posKey];

		positionSpawn = GetPositionForSpawn(posKey, positionSpawn, false);

		objTree = treeSpawn.Spawn(positionSpawn);
		objTree.transform.SetParent(positionSpawn);
		objTree.transform.position = new Vector3(objTree.transform.position.x, objTree.transform.position.y + 2f, objTree.transform.position.z);

		timeDecorationTree = timeRespawnDecorationTreeBase;

		DestroyByDistance(playerTransform, objTree);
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

		if(!platformSpawn.skipSpawn){
			positionSpawn = GetPositionForSpawn(posKey, positionSpawn);
			objObstacles = obstaclesSpawn.Spawn(positionSpawn);
			objObstacles.transform.SetParent(positionSpawn);

			GameObject highHurdle = GameObject.FindGameObjectWithTag("HighHurdle");
			if(highHurdle != null)
			{
				objObstacles.transform.position = new Vector3(objObstacles.transform.position.x, objObstacles.transform.position.y + 0.851f, objObstacles.transform.position.z);
				objHigh = objObstacles;
			}
			else
			{			
				objObstacles.transform.position = new Vector3(objObstacles.transform.position.x, objObstacles.transform.position.y + 0.49f, objObstacles.transform.position.z);
				objSpike = objObstacles;
			}
		}

		timeRespawnObstacles = timeRespawnObstaclesBase;
	}

	private void SpawnTerrestrial()
	{
		int posKey = Random.Range(0, platformSpawn.nextSpawnPointsPlatform.Length);
		Transform positionSpawn = platformSpawn.nextSpawnPointsPlatform[posKey];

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
		foreach (GameObject obj in objectsInstantiated) {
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

	private bool SearchGameObjectInSceneActivaded(GameObject objSearch)
	{
		GameObject objectFound = objectsInstantiated.Find(obj => obj.name == objSearch.name);

		if (objectFound == null)
		{
			return false;
		}
		else
		{
			return true;
		}
	}

	private int GetPositionInListObjects(GameObject objSearch)
	{
		int positionObject = -1;

		for (int i = 0; i < objectsInstantiated.Count; i++)
		{
			if (objectsInstantiated[i] == objSearch)
			{
				positionObject = i;
				break;
			}
		}
		return positionObject;
	}

	private void DestroyByDistance(Transform playerObj, GameObject obj)
	{
		if(Vector2.Distance(playerObj.position, obj.transform.position) > 40)
		{
			RemoveObjectsInScene(obj);
			Destroy(obj);
		}
	}

}