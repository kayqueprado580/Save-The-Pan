using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShaker : MonoBehaviour
{
	[Header("Camera Shaker Config")]
	[SerializeField] private Camera screenActual;
	[SerializeField] private float shakeMagnitude;
	[SerializeField] private float shakeTime;
	private Vector3 screenPositionInit;


	public void ShakeIt()
	{
		screenPositionInit = screenActual.transform.position;
		InvokeRepeating("StartShakingScreen", 0f, 0.005f);
		Invoke("StopShaking", shakeTime);
	}

	private void StartShakingScreen()
	{
		float shakingOffsetX = Random.value * shakeMagnitude * 2 - shakeMagnitude;
		float shakingOffsety = Random.value * shakeMagnitude * 2 - shakeMagnitude;

		Vector3 screenIntermediatePos = screenActual.transform.position;

		screenIntermediatePos.x += shakingOffsetX;
		screenIntermediatePos.y += shakingOffsety;

		screenActual.transform.position = screenIntermediatePos;
	}

	private void StopShaking()
	{
		CancelInvoke("StartShakingScreen");
		screenActual.transform.position = screenPositionInit;
	}
}
