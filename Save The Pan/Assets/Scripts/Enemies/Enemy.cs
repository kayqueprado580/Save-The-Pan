using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
	public int health;
	public int damage;

	public virtual void ApplyDamage(int auxDamage)
	{
		health -= auxDamage;

		if(health <= 0)
		{
			Debug.Log("Enemy Died");
			Destroy(gameObject);
		}
	}

	public void ApplyDamagePlayer(Collider2D collision)
	{
		if(collision.CompareTag("Player"))
		collision.GetComponent<Life>().TakeDamage(damage);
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
