using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowingPlayerCamera : MonoBehaviour
{
	private Transform player;
	private CameraShaker cameraShaker;
	private Life life;
	[SerializeField] private float speed, offset;
	// public float offset;

	void Start()
	{
		player = GameObject.FindGameObjectWithTag("Player").transform;
		life = GameObject.FindGameObjectWithTag("Player").GetComponent<Life>();
		cameraShaker = GetComponent<CameraShaker>();
	}

	void Update()
	{
		if(life.isTakeDamage)
		cameraShaker.ShakeIt();
	}

	void LateUpdate()
	{
		Vector3 newCameraPosition = new Vector3(player.position.x + offset, 0f, transform.position.z);
		transform.position = Vector3.Slerp(transform.position, newCameraPosition, speed * Time.deltaTime);
	}

}
