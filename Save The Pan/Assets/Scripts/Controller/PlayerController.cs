using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
	public static PlayerController instance;
	private Life life;
	[SerializeField] private float timeForDestructionObj;

	void Awake()
	{
		instance = this;
	}

	void Start()
	{
		life = GetComponent<Life>();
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
