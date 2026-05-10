using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class PLayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private BoxCollider2D coll;
    private SpriteRenderer sprite;
    private Animator anim;

    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 10f;

    private enum MovementState { idle, running, jumping, falling }

    [SerializeField] private AudioClip jumpSoundEffect;
    [SerializeField] private AudioClip deathSoundEffect;

    private bool isJumping = false;
	private bool isDead = false;

    public int maxJumps = 2;
    private int jumpCount = 0;
    private bool canJump = true;

    private KeypadDoor3 keypadDoor3;

    MovementState state;

    private void Start()
    {
        keypadDoor3 = FindObjectOfType<KeypadDoor3>();
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        state = MovementState.idle;
    }

    private void Update()
    {
        float dirX = Input.GetAxisRaw("Horizontal");

        rb.velocity = new Vector2(dirX * moveSpeed, rb.velocity.y);

        if (Input.GetButtonDown("Jump") && jumpCount < maxJumps)
        {
            keypadDoor3.SetJumping(true);
            isJumping = true;
            //Debug.Log("Spacebar pressed");
            //isJumping = true;
            //jumpSoundEffect.Play();
            //rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
            jumpCount++;
            AudioSource.PlayClipAtPoint(jumpSoundEffect, transform.position);
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        UpdateAnimationState(dirX);
    }

    private void UpdateAnimationState(float dirX)
    {
        if (dirX > 0f)
        {
            keypadDoor3.SetJumping(false);
            isJumping = false;
            state = MovementState.running;
            sprite.flipX = true;
        }
        else if (dirX < 0f)
        {
            keypadDoor3.SetJumping(false);
            isJumping = false;
            state = MovementState.running;
            sprite.flipX = false;
        }
        else if (rb.velocity.y > 0.1f)
        {
            isJumping = true;
            state = MovementState.jumping;
        }
        else if (rb.velocity.y < -0.1f && IsGrounded())
        {
            keypadDoor3.SetJumping(false);
            isJumping = false;
            state = MovementState.falling;
        }
        else
        {
            keypadDoor3.SetJumping(false);
            isJumping = false;
            state = MovementState.idle;
        }

        anim.SetInteger("state", (int)state);
        //anim.SetBool("isJumping", isJumping);
    }

    private bool IsGrounded()
    {
        //RaycastHit2D raycastHit = Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, 0.1f);
        //return raycastHit.collider != null;
        return true;
    }
	
	private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Saw"))
        {
			Debug.Log("xtipisame to saw");
            Die();
        }
		
		if (collision.gameObject.CompareTag("Enemy"))
        {
			Debug.Log("xtipisame to enemy");
            if(state != MovementState.falling)
            {
                Die();
            }
        }
		
		if (collision.gameObject.CompareTag("Platform"))
        {
			Debug.Log("xtipisame to platform");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Platform");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Platform2"))
        {
			Debug.Log("figame apo to platform2");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            GameObject platform = GameObject.FindGameObjectWithTag("Platform2");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Platform3"))
        {
			Debug.Log("figame apo to platform");
            GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Platform3");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Platform4"))
        {
			Debug.Log("figame apo to platform");
            GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Platform4");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Platform5"))
        {
			Debug.Log("figame apo to platform");
            GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Platform5");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Platform6"))
        {
			Debug.Log("figame apo to platform");
            GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Platform6");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Platform7"))
        {
			Debug.Log("figame apo to platform");
            GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Platform7");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Platform8"))
        {
			Debug.Log("figame apo to platform");
            GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Platform8");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Platform9"))
        {
			Debug.Log("figame apo to platform");
            GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Platform9");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Platform10"))
        {
			Debug.Log("figame apo to platform");
            GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Platform10");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }

        if (collision.gameObject.CompareTag("Elevator"))
        {
			Debug.Log("xtipisame to elevator");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Elevator");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Elevator2"))
        {
			Debug.Log("xtipisame to elevator");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Elevator2");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Elevator3"))
        {
			Debug.Log("xtipisame to elevator");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Elevator3");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Elevator4"))
        {
			Debug.Log("xtipisame to elevator");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Elevator4");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }
        if (collision.gameObject.CompareTag("Elevator5"))
        {
			Debug.Log("xtipisame to elevator");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
			GameObject platform = GameObject.FindGameObjectWithTag("Elevator5");
            jumpCount = 0;
            player.transform.SetParent(platform.transform);
        }

        if (collision.gameObject.CompareTag("Terrain")) 
        {
            jumpCount = 0;
        }
    }
	
	private void OnCollisionExit2D(Collision2D collision)
    {
		if (collision.gameObject.CompareTag("Platform"))
        {
			Debug.Log("figame apo to platform");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Platform2"))
        {
			Debug.Log("figame apo to platform");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Platform3"))
        {
			Debug.Log("figame apo to platform");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Platform4"))
        {
			Debug.Log("figame apo to platform");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Platform5"))
        {
			Debug.Log("figame apo to platform");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Platform6"))
        {
			Debug.Log("figame apo to platform");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Platform7"))
        {
			Debug.Log("figame apo to platform");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Platform8"))
        {
			Debug.Log("figame apo to platform");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Platform9"))
        {
			Debug.Log("figame apo to platform");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Platform10"))
        {
			Debug.Log("figame apo to platform");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }

        if (collision.gameObject.CompareTag("Elevator"))
        {
			Debug.Log("figame apo to elevator");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Elevator2"))
        {
			Debug.Log("figame apo to elevator");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Elevator3"))
        {
			Debug.Log("figame apo to elevator");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Elevator4"))
        {
			Debug.Log("figame apo to elevator");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
        if (collision.gameObject.CompareTag("Elevator5"))
        {
			Debug.Log("figame apo to elevator");
			GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(null);
        }
    }

    private void Die()
    {
        isDead = true;
        anim.SetTrigger("death");
		Debug.Log("pethane");
        AudioSource.PlayClipAtPoint(deathSoundEffect, transform.position);
        rb.bodyType = RigidbodyType2D.Static;
        Invoke("Respawn", 1);
    }

    private void Respawn()
    {
        isDead = false;
        anim.SetTrigger("respawn");
        rb.bodyType = RigidbodyType2D.Dynamic;
        transform.position = new Vector2(0.45f,0.26f);
    }
	private void UpdateJumpingState(bool jumping)
    {
        keypadDoor3.SetJumping(jumping);
    }
}
