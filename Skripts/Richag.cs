using UnityEngine;

public class Richag : MonoBehaviour
{
    public GameObject E;
    public Animator animator;
    private bool isPlayerInRange = false;
    public Gate gate;

    void Update()
    {
       
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            animator.SetBool("Down", true);
            RichagOpen();
        }
    }

    void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.CompareTag("Player"))
        {
            isPlayerInRange = true;  
            E.SetActive(true);          
        }    
    }
    
    void OnTriggerExit2D(Collider2D other) 
    {
        if(other.CompareTag("Player"))
        {
            isPlayerInRange = false;    
            E.SetActive(false);      
        }    
    }

    void Start() 
    {
        E.SetActive(false);
    }

    void RichagOpen()
    {
        gate.Starting();
    }
}
