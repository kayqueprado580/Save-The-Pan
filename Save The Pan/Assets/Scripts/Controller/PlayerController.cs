using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
	public static PlayerController instance;

	[Header("Manager Jump")]
	[Range(0,0.5f)]
	public float valueJumpCut = 0.25f;
	public float counterJump = 0.3f;
	public float timeGround = 0.2f;
	public float jumpForce = 8f;


	[Header("Manager Speed")]
	public float speedPlayer;
	[SerializeField] private float speedBase;
	[SerializeField] private float maxSpeed;

	[Header("Manager itens destroy in scene")]
	[SerializeField] private float timeForDestructionObj;

	private Life life;

	void Awake()
	{
		instance = this;
	}

	void Start()
	{
		life = GetComponent<Life>();

		UIController.instance.health = life.health;
		UIController.instance.heartsCount = life.heartsCount;

		speedPlayer = speedBase;
		GameController.instance.speed = speedPlayer;
	}

	void Update()
	{
		UIController.instance.health = life.health;
		GameController.instance.speed = speedPlayer;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if(other.CompareTag("PanDollar"))
		{
			GameController.instance.IncreasePanDollar();
			Destroy(other.gameObject, timeForDestructionObj);
		}

		if(other.CompareTag("Heart"))
		{
			GameController.instance.IncreaseLife();
			life.health += GameController.instance.life;
			GameController.instance.life = 0;
			Destroy(other.gameObject, timeForDestructionObj);
		}
	}
}
