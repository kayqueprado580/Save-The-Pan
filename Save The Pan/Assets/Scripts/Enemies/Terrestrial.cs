using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Terrestrial : Enemy
{
	public GameObject attackPrefab;
	public Transform pointForTrigger;
	public float throwTime, timeForDestruction;
	private float throwCount;

	void Start()
	{
		Destroy(this.gameObject, timeForDestruction);
	}
	
	void Update()
	{
		throwCount += Time.deltaTime;
		if(throwCount >= throwTime)
		{
			SpawnBomb();
			throwCount = 0f;
		}

		DestroyAfterCam();
	}

	private void SpawnBomb()
	{
		Instantiate(attackPrefab, pointForTrigger.position, pointForTrigger.rotation);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		ApplyDamagePlayer(collision);
		AttackCollision(collision);
	}
}
