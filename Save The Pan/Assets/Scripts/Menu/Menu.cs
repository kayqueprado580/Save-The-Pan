using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
	void Start()
	{
		Time.timeScale = 0;
	}

	public void RestartGame()
	{
		SceneManager.LoadScene(1);
		Time.timeScale = 1;
	}
}
