using UnityEngine;

public class LootBox : MonoBehaviour
{
    public GameObject E;
    public Flask flask;
    private bool isPlayerInRange = false;

    void Update()
    {
       
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            flask.FlaskNow += 2;
            flask.UpdateText();
            Destroy(gameObject);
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
}