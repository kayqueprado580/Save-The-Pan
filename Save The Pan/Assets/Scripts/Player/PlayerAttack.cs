using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
	[Header("Attack")]
	[SerializeField] private GameObject prefabDistanceAttack;
	[SerializeField] private Transform positionSpawnAttack;
	[SerializeField] private float velocityAttackDistance = 8;
	[SerializeField] private float cooldownAttack = 0.7f;
	private bool isAttacking;
	
	void Update()
	{
		if(Input.GetButtonDown("Fire1"))
		DistanceAttack();
	}

	private void DistanceAttack()
	{
		if(!isAttacking)
		StartCoroutine(Attacking());
	}

	IEnumerator Attacking()
	{
		isAttacking = true;

		InstantieAttack(prefabDistanceAttack, velocityAttackDistance);

		yield return new WaitForSeconds(cooldownAttack);

		isAttacking = false;
	}

	private void InstantieAttack(GameObject prefab, float velocity)
	{
		GameObject attack = Instantiate(prefab, positionSpawnAttack.position, transform.rotation);

		attack.GetComponent<Rigidbody2D>().velocity =  new Vector2(velocity, 0);
	}
}
