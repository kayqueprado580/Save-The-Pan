using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
	public int health;
	public int damage;
	public float valueDistanceForDestroy, timeForDestruction;

	private Transform positionCamera;

	void Awake()
	{
		positionCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Transform>();
	}

	public virtual void ApplyDamage(int auxDamage)
	{
		health -= auxDamage;

		if(health <= 0)
		{
			SpawnController.instance.RemoveObjectsInScene(gameObject);
			Destroy(gameObject);
			GameController.instance.IncreaseScoreAfterEnemyDie();
		}
	}

	public void DestroyAfterCam()
	{
		if(Vector2.Distance(transform.position, positionCamera.position) > valueDistanceForDestroy)
		{
			SpawnController.instance.RemoveObjectsInScene(gameObject);
			Destroy(gameObject);
		}
	}

	public void ApplyDamagePlayer(Collider2D collision)
	{
		if(collision.CompareTag("Player"))
		{
			collision.GetComponent<Life>().TakeDamage(damage);
			SpawnController.instance.RemoveObjectsInScene(gameObject);
			Destroy(gameObject);
		}
	}

	public void AttackCollision(Collider2D collision)
	{
		if(collision.CompareTag("Attack"))
		{
			ApplyDamage(collision.GetComponent<AttackDistance>().damage);
			collision.GetComponent<AttackDistance>().DestroyAttack();
		}
	}


}
