using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
	void Start()
	{
		PauseGameMenu();
	}

	void Update()
	{
		if(Input.GetKeyDown(KeyCode.Escape))
		{
			QuitGameMenu();
		}
	}

	public void RestartGame()
	{
		SceneManager.LoadScene(1);
		ResumeGameMenu();
	}

	public void ResumeBtn()
	{
		ResumeGameMenu();
		UIController.instance.PauseGameFade(false);
	}

	public void QuitGameBtn()
	{
		QuitGameMenu();
	}

	public void BackMenu()
	{
		SceneManager.LoadScene(0);
	}

	private void PauseGameMenu()
	{
		Time.timeScale = 0;
	}

	private void ResumeGameMenu()
	{
		Time.timeScale = 1;
	}

	private void QuitGameMenu()
	{
    #if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
    #else
		Application.Quit();
    #endif
	}
}
