using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacles : MonoBehaviour
{

	void Start()
	{
		Destroy(this.gameObject, 30f);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if(collision.CompareTag("Player"))
		collision.GetComponent<Life>().TakeDamage(1);
	}
}
