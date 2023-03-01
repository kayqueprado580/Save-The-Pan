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

	void Start()
	{
		Destroy(this.gameObject, timeForDestruction);
	}
	
	void Update()
	{
		if(Vector2.Distance(transform.position, positionCamera.position) > valueDistanceForDestroy)
		Destroy(this.gameObject);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if(collision.CompareTag("Player"))
		collision.GetComponent<Life>().TakeDamage(1);
	}
}
