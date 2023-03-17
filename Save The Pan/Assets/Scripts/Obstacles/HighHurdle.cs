using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HighHurdle : MonoBehaviour
{
	public float valueDistanceForDestroy;
	private Transform positionCamera;

	void Awake()
	{
		positionCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Transform>();
	}
	
	void Update()
	{
		if(Vector2.Distance(transform.position, positionCamera.position) > valueDistanceForDestroy)
		{
			SpawnController.instance.RemoveObjectsInScene(gameObject);
			Destroy(gameObject);
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if(collision.CompareTag("Player"))
		collision.GetComponent<Life>().TakeDamage(1);
	}
}
