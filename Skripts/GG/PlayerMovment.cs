using UnityEngine;
using System.Collections;

public class PlayerMovment : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    
    [Header("Настройки переката")]
    [SerializeField] private float rollSpeed = 15f;
    [SerializeField] private float rollDuration = 0.3f;
    [SerializeField] private float rollCooldown = 0.5f;
    
    [Header("Коллайдеры")]
    [SerializeField] private Collider2D additionalCollider; // Добавьте этот коллайдер в инспекторе
    
    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer spriteRenderer;
    public Animator animator;
    private float moveInput;
    
    private bool isRolling = false;
    private bool canRoll = true;
    private float rollDirection = 1f;
    

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (!isRolling)
        {
            if (Input.GetKey(KeyCode.A))
            {
                moveInput = -1f;
                spriteRenderer.flipX = true;
                animator.SetBool("isRun", true);
                rollDirection = -1f;
            }
            else if (Input.GetKey(KeyCode.D))
            {
                moveInput = 1f;
                spriteRenderer.flipX = false;
                animator.SetBool("isRun", true);
                rollDirection = 1f;
            }
            else
            {
                moveInput = 0f;
            }
            
            if (Input.GetKeyUp(KeyCode.A))
            {
                animator.SetBool("isRun", false);
            }
            if (Input.GetKeyUp(KeyCode.D))
            {
                animator.SetBool("isRun", false);
            }
        }
        else
        {
            moveInput = 0f;
        }
        
        if (Input.GetKeyDown(KeyCode.LeftShift) && !isRolling && canRoll)
        {
            StartRoll();
        }

        if(isRolling)
        {
            col.enabled = false;
            if (additionalCollider != null) // Отключаем дополнительный коллайдер
            {
                additionalCollider.enabled = false;
            }
        }
        if(!isRolling)
        {
            col.enabled = true;
            if (additionalCollider != null) // Включаем дополнительный коллайдер
            {
                additionalCollider.enabled = true;
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isRolling)
        {
            rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(rollDirection * rollSpeed, rb.linearVelocity.y);
        }
    }
    
    private void StartRoll()
    {
        StopAllCoroutines(); 
        StartCoroutine(RollCoroutine());
    }
    
    private IEnumerator RollCoroutine()
    {
        isRolling = true;
        canRoll = false;
        
        animator.SetTrigger("DodgeRollStart");
        
        yield return null; 
        
        float elapsed = 0f;
        while (elapsed < rollDuration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        isRolling = false;
        animator.SetTrigger("DodgeRollEnd");
        
        yield return new WaitForSeconds(rollCooldown);
        canRoll = true;
    }
}