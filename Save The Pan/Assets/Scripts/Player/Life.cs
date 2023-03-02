using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Life : MonoBehaviour
{
	[SerializeField] private SpriteRenderer spriteRenderer;
	public int health, heartsCount;
	public bool isTakeDamage;
	private bool recovery = true;


	public void TakeDamage(int damage)
	{
		if(recovery){
			recovery = false;
			isTakeDamage = true;
			
			health = health - damage;
			StartCoroutine(Flick());
			if(health <= 0)
			{
				PlayerController.instance.GameOverPlayer();
			}
		}
	}

	IEnumerator Flick()
	{
		spriteRenderer.enabled = false;
		yield return new WaitForSeconds(0.2f);
		spriteRenderer.enabled = true;
		yield return new WaitForSeconds(0.2f);
		spriteRenderer.enabled = false;
		yield return new WaitForSeconds(0.2f);
		spriteRenderer.enabled = true;
		yield return new WaitForSeconds(0.2f);
		recovery = true;
		isTakeDamage = false;
	}
}
