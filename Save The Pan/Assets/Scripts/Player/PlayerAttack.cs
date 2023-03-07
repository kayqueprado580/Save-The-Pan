using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
	[Header("Attack")]
	[SerializeField] private GameObject prefabDistanceAttack;
	[SerializeField] private Transform positionSpawnAttack;
	private float velocityAttackDistance;
	private float cooldownAttack;
	private bool isAttacking;

	void Start()
	{
		velocityAttackDistance = PlayerController.instance.velocityAttackDistance;
		cooldownAttack = PlayerController.instance.cooldownAttack;
	}
	
	void Update()
	{
		if(!GameController.MOBILE){
			if(Input.GetButtonDown("Fire1"))
			DistanceAttack();
		}

		velocityAttackDistance = PlayerController.instance.velocityAttackDistance;
		cooldownAttack = PlayerController.instance.cooldownAttack;
	}

	public void DistanceAttack()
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
