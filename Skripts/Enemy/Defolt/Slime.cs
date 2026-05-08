using UnityEngine;

public class Slime : MonoBehaviour
{
    public int HealthMax = 100;
    public int HealthNow;
    public Animator animator;
    public GameObject Player;
    private SpriteRenderer spriteRenderer;
    public float moveSpeed = 1.5f;
    public Rigidbody2D rb;
    private bool hasJumped = false;  


    private void Start() 
    {
        HealthNow = HealthMax;
        spriteRenderer = GetComponent<SpriteRenderer>();
 
    }
    
    public void GetDamage(int damage)
    {
        if(HealthNow - damage > 0)
        {
            HealthNow -= damage;
        }
        else
        {
            Die();
        }
    }

    void Die()
    {
        animator.SetTrigger("Die");
    }


    void OnAnimationEnd()
    {
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            Health health = other.gameObject.GetComponent<Health>();
            health.GetDamage();
        }
    }

    private void Update() 
    {
        CheckGGPosition();    
    }

    void CheckGGPosition()
    {
        float slimeX = transform.position.x;
        float playerX = Player.transform.position.x;
        float distance = Mathf.Abs(slimeX - playerX);

        if(slimeX > playerX)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            spriteRenderer.flipX = true;
        }

        if(distance > 4 && distance < 10)
        {
            MoveToPlayer();
            hasJumped = false; 
        }
        if(distance < 4 && !hasJumped) 
        {
            AtackPlayer();
            hasJumped = true; 
        }
    }
    void MoveToPlayer()
    {
        float slimeX = transform.position.x;
        float playerX = Player.transform.position.x;
        
        if(slimeX > playerX)
        {
            transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        }
        else
        {
            transform.position += Vector3.right * moveSpeed * Time.deltaTime;
        }
    }

    void AtackPlayer()
    {
        float slimeX = transform.position.x;
        float playerX = Player.transform.position.x;
        float jumpForce = 5f;
        
        if(slimeX > playerX)
        {
            rb.linearVelocity = new Vector2(-jumpForce, jumpForce - 2);
        }
        else
        {
            rb.linearVelocity = new Vector2(jumpForce, jumpForce - 2);
        }
    }
}