using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIController : MonoBehaviour
{
	public static UIController instance;

	[Header("Score Points")]
	[SerializeField] private TextMeshProUGUI scoreText;

	[Header("Mechanic Health")]
	public Image[] hearts;
	public Sprite heart, noHeart;
	public int health, heartsCount;

	void Awake()
	{
		instance = this;
	}

	void Start()
	{

	}

	void Update()
	{
		MechanicHearts();
	}

	public void UpdateScore(int score)
	{
		scoreText.text = score.ToString();
	}

	private void MechanicHearts()
	{
		for(int i = 0; i < hearts.Length; i++)
		{

			if(i < health)
			{
				hearts[i].sprite = heart;
			}
			else
			{
				hearts[i].sprite = noHeart;
			}

			if(i < heartsCount)
			{
				hearts[i].enabled = true;
			}
			else
			{
				hearts[i].enabled = false;
			}
		}
	}

}