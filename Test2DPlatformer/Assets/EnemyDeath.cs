using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDeath : MonoBehaviour
{

    [SerializeField] private AudioClip deathSoundEffect;

    private void Start()
    {
        //anim = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
			Debug.Log("player touched me!!");
            Die();
        }
    }

    private void Die()
    {
        // Play death animation or perform other death-related actions
        //anim.SetTrigger("death");
		
		Collider2D[] colliders = GetComponents<Collider2D>();

        AudioSource.PlayClipAtPoint(deathSoundEffect, transform.position);

        foreach (Collider2D collider in colliders)
        {
            collider.enabled = false;
        }
		
        Destroy(gameObject, 1f); // Destroy the enemy object after 1 second
    }
}
