using System.Collections;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public float maxJumpForce = 14f;
    private Animator anim;
    private Rigidbody2D rb;
    private bool isGrounded;

    void Start()
    {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>(); 

           
            if (anim == null)
            {
                Debug.LogError("Animator component not found on Player!");
            }
        }
    

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Collectible"))
        {
           
        }
      
    }

    void Update()
    {
        float move = Input.GetAxis("Horizontal");
        float currentSpeed = moveSpeed;
        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);
        bool isMoving = Mathf.Abs(move) > 0.01f;

        anim.SetBool("IsWalking", isMoving);
        if (move > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (move < 0)
        {
            // Facing Left
            transform.localScale = new Vector3(-1, 1, 1);
        }

        if (Input.GetButtonDown("Jump") && isGrounded)
            StartCoroutine(JumpRoutine());

        //example to see how the death animation works but later you can tie with the death script 
        if (Input.GetKeyDown(KeyCode.K))
        {
            Die();
        }
    }

    private IEnumerator JumpRoutine()
    {
        anim.SetTrigger("Jump");
        float holdTime = 0f;
        while (Input.GetButton("Jump") && holdTime < 1f)
        {
            holdTime += Time.deltaTime;
            yield return null;
        }
          
        float jumpPower = Mathf.Lerp(jumpForce, maxJumpForce, holdTime);
        rb.velocity = new Vector2(rb.velocity.x, jumpPower);
    }
    public void Die()
    {
        if (anim != null)
        {
            anim.SetTrigger("Die");
            rb.velocity = Vector2.zero;
            this.enabled = false;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
            isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }
}