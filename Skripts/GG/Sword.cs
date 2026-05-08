using UnityEngine;

public class Sword : MonoBehaviour
{
    public Animator animator;
    public int Damage;

    private void Update() 
    {
        if(Input.GetMouseButtonDown(0))
        {
            Attack();
        }    
    }


    void Attack()
    {
        animator.SetTrigger("AttackStart");
    }

    void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.CompareTag("Enemy"))
        {
            Slime slime = other.GetComponent<Slime>();

            slime.GetDamage(Damage);       
        }    
    }
}
