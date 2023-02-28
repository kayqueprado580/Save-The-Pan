using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Life : MonoBehaviour
{
	[SerializeField] SpriteRenderer spriteRenderer;

	// [Header("Mechanic Health")]
	// public Image[] hearts;
	// public Sprite heart, noHeart;
	public int health, heartsCount;
	public bool isTakeDamage;
	private bool recovery = true;

	// void Update()
	// {
	// 	MechanicHearts();
	// }

	// private void MechanicHearts()
	// {
	// 	for(int i = 0; i < hearts.Length; i++)
	// 	{

	// 		if(i < health)
	// 		{
	// 			hearts[i].sprite = heart;
	// 		}
	// 		else
	// 		{
	// 			hearts[i].sprite = noHeart;
	// 		}

	// 		if(i < heartsCount)
	// 		{
	// 			hearts[i].enabled = true;
	// 		}
	// 		else
	// 		{
	// 			hearts[i].enabled = false;
	// 		}
	// 	}
	// }

	public void TakeDamage(int damage)
	{
		if(recovery){
			recovery = false;
			isTakeDamage = true;
			
			health = health - damage;
			StartCoroutine(Flick());
			if(health <= 0)
			{
				Debug.Log("Game Over");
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
