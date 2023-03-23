using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
	public static GameController instance;

	public static bool DEVELOPMENT, MOBILE, ANDROID, IOS;

	public int life, panDollar, highscore;
	public float score, speed, valueTimeDecreaseForSpawns;

	private Transform player, positionCamera;

	void Awake()
	{
		instance = this;

		#if UNITY_ANDROID
		DEVELOPMENT = false;
		MOBILE = true;
		ANDROID = true;
		#endif
		#if UNITY_IOS
		DEVELOPMENT = false;
		MOBILE = true;
		IOS = true;
		#endif
		#if UNITY_EDITOR
		MOBILE = false;
		IOS = false;
		ANDROID = false;
		DEVELOPMENT = true;
    #endif
	}

	void Start()
	{
		positionCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Transform>();
		player = GameObject.FindGameObjectWithTag("Player").transform;
	}

	void Update()
	{
		score += Time.deltaTime * speed;
		UIController.instance.UpdateScore((int)score);

		if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Menu))
		QuitGame();

		ManagerHighScore();
		ManagerInputForPauseOrQuitGame();
	}

	void OnApplicationPause(bool pauseStatus)
	{
		int scene = GetIndexSceneActive();
		if(!PlayerController.instance.isGameOver && pauseStatus && scene == 1)
		FadePauseMenu();
	}

	public bool GetDistanceCameraAndPlayer()
	{
		bool isGameOver = false;

		if(Vector2.Distance(player.position, positionCamera.position) > 10)
		isGameOver = true;

		return isGameOver;
	}

	public void ManagerLevelDifficulty()
	{
		PlayerController.instance.IncreaseSpeed();
		PlayerController.instance.IncreaseVelocityAttack();
		PlayerController.instance.DescreaseCoolDownAttack();
		SpawnController.instance.DecreaseTimeRespawn(valueTimeDecreaseForSpawns);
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

	public void PauseGame()
	{
		Time.timeScale = 0;
	}

	public void ResumeGame()
	{
		Time.timeScale = 1;
	}

	public void QuitGame()
	{
		// if(DEVELOPMENT)
		// UnityEditor.EditorApplication.isPlaying = false;

		// if(!DEVELOPMENT)
		// Application.Quit();

		#if UNITY_STANDALONE
		Application.Quit();
    #endif
    #if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
    #endif
	}

	public void SaveHighScore(int highscore)
	{
		PlayerPrefs.SetInt("highscore", highscore);
		PlayerPrefs.Save();
	}

	public int GetIndexSceneActive()
	{
		int sceneIndex = SceneManager.GetActiveScene().buildIndex;
		return sceneIndex;
	}

	private void ManagerInputForPauseOrQuitGame()
	{
		if(Input.GetKeyDown(KeyCode.Escape))
		QuitGame();
		

		if(Input.GetKeyDown(KeyCode.Menu) || Input.GetKeyDown(KeyCode.Pause))
		FadePauseMenu();
	}

	private void ManagerHighScore()
	{
		int scoreAux = (int)score;
		highscore = PlayerPrefs.GetInt("highscore");

		if(scoreAux > highscore)
		{
			UIController.instance.UpdateHighScore(scoreAux);
		}
	}

	private void FadePauseMenu()
	{
		PauseGame();
		UIController.instance.PauseGameFade(true);
	}
}
