using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
	void Start()
	{
		GameController.instance.PauseGame();
	}

	public void RestartGame()
	{
		SceneManager.LoadScene(1);
		GameController.instance.ResumeGame();
	}

	public void ResumeBtn()
	{
		GameController.instance.ResumeGame();
		UIController.instance.PauseGameFade(false);
	}

	public void QuitGameBtn()
	{
		GameController.instance.QuitGame();
	}

	public void BackMenu()
	{
		SceneManager.LoadScene(0);
	}
}
