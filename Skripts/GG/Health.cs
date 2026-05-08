using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public GameObject HearteOne;
    public GameObject HearteTwo; 
    public GameObject HearteThree;  
    public Animator animator;
    public int HpNow;
    private int HpMax = 3;

    private void Start() 
    {
        HpNow = HpMax;    
    }
    public void GetDamage()
    {
        HpNow -= 1;
        animator.SetTrigger("GetHitStart");
        animator.SetTrigger("GetHitEnd");
        if(HpNow == 0)
        {
            Die();
        }
        else
        {
            switch(HpNow)
            {
                case 2:
                    HearteThree.SetActive(false);
                break;

                case 1:
                    HearteTwo.SetActive(false);
                break;
            }
        }
    }

    public void GetHeal()
    {
        if(HpNow < HpMax)
        {
            HpNow += 1;
            switch(HpNow)
            {
                case 2:
                    HearteTwo.SetActive(true);
                break;
                
                case 3:
                    HearteThree.SetActive(true);
                break;
            }
        }  
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            GetHeal();
        }  
        if (Input.GetKeyDown(KeyCode.P))
        {
            GetDamage();
        }  
    }

    void Die()
    {
        Debug.Log("умер");
    }
    
}