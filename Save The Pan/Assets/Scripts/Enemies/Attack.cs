using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
	private Rigidbody2D rig;
	public int damage;
	public float xAxis;
	public float yAxis;

	void Start()
	{
		rig = GetComponent<Rigidbody2D>();
		rig.AddForce(new Vector2(xAxis, yAxis), ForceMode2D.Impulse);
		
		Destroy(this.gameObject, 10f);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if(collision.CompareTag("Player"))
		{
			collision.GetComponent<Life>().TakeDamage(damage);
			Destroy(this.gameObject);
		}

		if(collision.gameObject.layer == 3)
		{
			Destroy(this.gameObject);
		}
	}
}
