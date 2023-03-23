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
	private int highscore;

	[Header("Game Over")]
	[SerializeField] private GameObject panelGameover;

	[Header("Resume Game")]
	[SerializeField] private GameObject panelPauseGame;

	[Header("Manager Buttons Mobile")]
	[SerializeField] private GameObject btnMobile;
	[SerializeField] private GameObject btnJump;
	[SerializeField] private Color colorBtnPressd;
	private Color colorBtnJumpBase;

	void Awake()
	{
		instance = this;
		GameOverTrigger(false);
		PauseGameFade(false);

		if(GameController.MOBILE)
		btnMobile.SetActive(true);

		if(GameController.DEVELOPMENT)
		btnMobile.SetActive(false);
	}

	void Start()
	{
		highscore = PlayerPrefs.GetInt("highscore", highscore);
		UpdateHighScore(highscore);
	}

	void Update()
	{
		MechanicHearts();
	}

	public bool GetActiveSelfGameOver()
	{
		bool flag = false;
		if (panelGameover.activeSelf) {
			flag = true;
		}
		return flag;
	}

	public void GameOverTrigger(bool flag)
	{
		panelGameover.SetActive(flag);
	}

	public void PauseGameFade(bool flag)
	{
		panelPauseGame.SetActive(flag);
	}

	public void UpdateHighScore(int score)
	{
		highScore.text = score.ToString();
	}

	public void UpdateScore(int score)
	{
		scoreText.text = score.ToString();
	}

	public void PressBtnJump()
	{
		colorBtnJumpBase = btnJump.GetComponent<Image>().color;
		btnJump.GetComponent<Image>().color = colorBtnPressd;
	}

	public void DepressBtnJump()
	{
		btnJump.GetComponent<Image>().color = colorBtnJumpBase;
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