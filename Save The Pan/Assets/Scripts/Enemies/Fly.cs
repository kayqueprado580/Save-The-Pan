using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fly : Enemy
{
	private Rigidbody2D rig;
	[SerializeField] private float speed;

	void Start()
	{
		rig = GetComponent<Rigidbody2D>();
		Destroy(this.gameObject, timeForDestruction);

		transform.eulerAngles = new Vector2(0,180);
	}

	void FixedUpdate()
	{
		Movement();
	}

	private void Movement()
	{
		rig.velocity = Vector2.left * speed;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		ApplyDamagePlayer(collision);
		AttackCollision(collision);
	}

}
