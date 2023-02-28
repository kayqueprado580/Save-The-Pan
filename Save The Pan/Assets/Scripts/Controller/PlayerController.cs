using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
	public static PlayerController instance;
	public float speedBase;
	public float speedPlayer;
	[SerializeField] private float maxSpeed;
	[SerializeField] private float timeForDestructionObj;
	private Life life;
	private Player playerMovement;

	void Awake()
	{
		instance = this;
	}

	void Start()
	{
		life = GetComponent<Life>();
		playerMovement = GetComponent<Player>();
		UIController.instance.health = life.health;
		UIController.instance.heartsCount = life.heartsCount;
		GameController.instance.speed = playerMovement.speed;
	}

	void Update()
	{
		UIController.instance.health = life.health;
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
			Destroy(other.gameObject, timeForDestructionObj);
		}
	}
}
