using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{

	// [Header("Components")]
	// public Animator animator;
	private Rigidbody2D rig;

	[Header("Attributes")]
	public float speed;
	[SerializeField] private float jumpForce;
	private bool isGrounded;


	void Start()
	{
		rig = GetComponent<Rigidbody2D>();
	}

	void Update()
	{
		if (Input.GetButtonDown("Jump")) {
			Jump();
		}
	}

	void FixedUpdate()
	{
		Movement();
	}

	private void Jump()
	{
		if(isGrounded)
		{
			rig.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
			isGrounded = false;
		}
	}

	private void Movement()
	{
		rig.velocity = new Vector2(speed, rig.velocity.y);
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if(collision.gameObject.layer == 3)
		{
			isGrounded = true;
		}
	}
}
