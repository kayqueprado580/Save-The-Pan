using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
	public static PlayerController instance;

	[SerializeField] private Animator anim;

	[Header("Manager GameOver Game")]
	public bool isGameOver;

	[Header("Manager Jump")]
	[Range(0,0.5f)]
	public float valueJumpCut;
	public float counterJump;
	public float timeGround;
	public float jumpForce;

	[Header("Manager Speed")]
	public float speedPlayer;
	[SerializeField] private float speedBase;
	[SerializeField] private float maxSpeed;

	[Header("Manager Attack")]
	public float velocityAttackDistance;
	public float cooldownAttack;
	[SerializeField] private float maxVelocityAttack;
	[SerializeField] private float minCoolDownAttack;

	[Header("Manager itens destroy in scene")]
	[SerializeField] private float timeForDestructionObj;

	private Life life;

	private CameraShaker cameraShaker;

	void Awake()
	{
		instance = this;
	}

	void Start()
	{
		life = GetComponent<Life>();
		cameraShaker = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<CameraShaker>();

		UIController.instance.health = life.health;
		UIController.instance.heartsCount = life.heartsCount;

		speedPlayer = speedBase;
		GameController.instance.speed = speedPlayer;
		
		GameController.instance.ResumeGame();
	}

	void Update()
	{
		UIController.instance.health = life.health;
		GameController.instance.speed = speedPlayer;

		isGameOver = GameController.instance.GetDistanceCameraAndPlayer();

		if(isGameOver)
		GameOverPlayer();
	}
	public void SetRunAnim()
	{
		anim.SetInteger("transition", 0);
	}

	public void SetJumpAnim()
	{
		anim.SetInteger("transition", 1);
	}

	public void SetFallAnim()
	{
		anim.SetInteger("transition", 2);
	}

	public void IncreaseSpeed()
	{
		speedPlayer *= 1.15f;
		if(speedPlayer > maxSpeed)
		speedPlayer = maxSpeed;
	}

	public void IncreaseVelocityAttack()
	{
		velocityAttackDistance *= 1.15f;
		if(velocityAttackDistance > maxVelocityAttack)
		velocityAttackDistance = maxVelocityAttack;
	}

	public void DescreaseCoolDownAttack()
	{
		cooldownAttack = cooldownAttack - 0.05f;
		if(cooldownAttack < minCoolDownAttack)
		cooldownAttack = minCoolDownAttack;
	}

	public void GameOverPlayer()
	{
		isGameOver = true;
		GameController.instance.PauseGame();
		UIController.instance.GameOverTrigger(true);
		cameraShaker.StopShaking();
		cameraShaker.shakeMagnitude = 0f;

		int score = (int)GameController.instance.score;
		int highscore = PlayerPrefs.GetInt("highscore");

		if(score > highscore)
		{
			GameController.instance.SaveHighScore(score);
		}
		else
		{
			GameController.instance.SaveHighScore(highscore);
		}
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
