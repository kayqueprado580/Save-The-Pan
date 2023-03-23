using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{

	// [Header("Components")]
	// public Animator animator;
	private Rigidbody2D rig;

	private float speed, jumpForce, counterJump, timeGround, counterJumpRef, timeGroundRef;
	private bool isGrounded, isJumping, isPressedBtn;

	void Start()
	{
		rig = GetComponent<Rigidbody2D>();

		counterJump = PlayerController.instance.counterJump;
		timeGround = PlayerController.instance.timeGround;

		counterJumpRef = counterJump;
		timeGroundRef = timeGround;
	}

	void Update()
	{
		jumpForce = PlayerController.instance.jumpForce;
		speed = PlayerController.instance.speedPlayer;

		timeGround -= Time.deltaTime;

		if(isGrounded)
		timeGround = timeGroundRef;

		if(!GameController.MOBILE){
			if (Input.GetButtonDown("Jump")) 
			{
				JumpValid();
			}

			if(Input.GetButton("Jump"))
			counterJump -= Time.deltaTime;


			if(Input.GetButtonUp("Jump"))
			{
				counterJump = counterJumpRef;
				CutJump();
			}
		}

		if(isPressedBtn)
		counterJump -= Time.deltaTime;

		if(isGrounded)
		PlayerController.instance.SetRunAnim();
	}

	void FixedUpdate()
	{
		Movement();
	}

	public void JumpValid()
	{
		if(!isJumping)
		{
			isJumping = true;
			
			if(isPressedBtn)
			UIController.instance.PressBtnJump();

			Jump();
		}
	}

	public void UIBtnDown()
	{
		isPressedBtn = true;
		JumpValid();
	}

	public void UIBtnUp()
	{
		isPressedBtn = false;
		counterJump = counterJumpRef;
		CutJump();
		UIController.instance.DepressBtnJump();
	}

	private void Jump()
	{
		if(timeGround > 0 && counterJump > 0)
		{
			PlayerController.instance.SetJumpAnim();

			rig.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
			isGrounded = false;
		}
		else 
		{
			isJumping = false;
		}
	}

	private void CutJump()
	{
		if(!isGrounded && rig.velocity.y > 0)
		{
			PlayerController.instance.SetFallAnim();
			rig.velocity = new Vector2(rig.velocity.x, rig.velocity.y * PlayerController.instance.valueJumpCut);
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
			isJumping = false;
		}
	}
}
