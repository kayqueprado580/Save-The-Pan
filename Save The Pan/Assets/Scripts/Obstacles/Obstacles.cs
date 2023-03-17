using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacles : MonoBehaviour
{
	public float timeForDestruction, valueDistanceForDestroy;
	private Transform positionCamera;

	void Awake()
	{
		positionCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Transform>();
	}

	// void Start()
	// {
		// Destroy(gameObject, timeForDestruction);
		// StartCoroutine(RemoveListObjectsAfterTime());
	// }
	
	void Update()
	{
		if(Vector2.Distance(transform.position, positionCamera.position) > valueDistanceForDestroy)
		{
			// SpawnController.instance.RemoveObjectInScene(this.gameObject);
			// SpawnController.instance.RemoveListObjects(gameObject);
			// Destroy(gameObject);
		}
	}

	private IEnumerator RemoveListObjectsAfterTime()
	{
		float time = timeForDestruction - 0.5f;
		yield return new WaitForSeconds(time);
		// SpawnController.instance.RemoveListObjects(gameObject);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if(collision.CompareTag("Player"))
		collision.GetComponent<Life>().TakeDamage(1);
	}
}
