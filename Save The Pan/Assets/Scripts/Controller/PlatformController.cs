using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformController : MonoBehaviour
{

	public static PlatformController instance;

	[Header("Manager Platform")]
	public List<GameObject> earlyPlatforms = new List<GameObject>();
	public List<GameObject> endPlatforms = new List<GameObject>();
	public List<GameObject> activePlatforms = new List<GameObject>();
	public SpawnPlatform platformSpawn;
	public bool isModifiablePlatforms;

	void Awake()
	{
		instance = this;
	}

	void Start()
	{
		platformSpawn = GetComponent<SpawnPlatform>();
	}

	public void AddPlatformsList(List<GameObject> plat)
	{
		for(int i = 0; i < plat.Count; i++)
		{
			activePlatforms.Add(plat[i]);
		}
	}

	//FEATURE
	public void DestroyPlatformsOldest()
	{
		foreach (GameObject platform in activePlatforms) {
			if(platform.gameObject.tag == "Platform Ice")
			{
				Debug.Log("Destroy Ice Platform...");
			}
			if(platform.gameObject.tag == "Forest")
			{
				Debug.Log("Destroy Forest Platform...");
			}
		}
	}

	// public void RemovePlatformsList(List<GameObject> plat)
	// {
	// 	for(int i = 0; i < plat.Count; i++)
	// 	{
	// 		activePlatforms.Add(plat[i]);
	// 	}
	// }

}
