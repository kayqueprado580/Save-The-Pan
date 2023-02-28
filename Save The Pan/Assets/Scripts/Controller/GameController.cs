using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
	public int life, panDollar;
	public float score, speed;
	public static GameController instance;

	void Awake()
	{
		instance = this;
	}

	void Update()
	{
		score += Time.deltaTime * speed;
		UIController.instance.UpdateScore((int)score);
	}

	public void IncreaseScoreAfterEnemyDie()
	{
		score += 3f;
	}

	public void IncreaseLife()
	{
		life++;
		score += 3f;
	}

	public void IncreasePanDollar()
	{
		panDollar++;
		score += 10f;
	}
}
