using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
	public int life, panDollar;
	
	public static GameController instance;
	void Awake()
	{
		instance = this;
	}

	public void IncreaseLife()
	{
		life++;
	}

	public void IncreasePanDollar()
	{
		panDollar++;
	}
}
