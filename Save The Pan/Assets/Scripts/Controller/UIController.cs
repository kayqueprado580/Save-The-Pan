using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIController : MonoBehaviour
{
	public static UIController instance;

	[Header("Mechanic Health")]
	public int health, heartsCount;
	[SerializeField] private Image[] hearts;
	[SerializeField] private Sprite heart, noHeart;

	[Header("Score Points")]
	[SerializeField] private TextMeshProUGUI scoreText;

	[Header("HighScore Points")]
	[SerializeField] private TextMeshProUGUI highScore;

	void Awake()
	{
		instance = this;

		UpdateHighScore(99999);
	}

	void Update()
	{
		MechanicHearts();
	}

	public void UpdateHighScore(int score)
	{
		highScore.text = score.ToString();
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