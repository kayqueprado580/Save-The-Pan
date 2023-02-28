using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackDistance : MonoBehaviour
{
	public int damage;
	[SerializeField] private float time;

	void Start()
	{
		Invoke("DestroyAttack", time);
	}

	public void DestroyAttack()
	{
		Destroy(this.gameObject);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if(collision.gameObject.layer == 3){
			DestroyAttack();
		}
	}
}
