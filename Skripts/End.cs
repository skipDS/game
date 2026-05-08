using UnityEngine;
using UnityEngine.Rendering.Universal;

public class End : MonoBehaviour
{
    public Light2D light;
    public GameObject textDemo;
    private bool Ending = false;

    private void Update()   
    {
        if(Ending)
        {
            light.intensity -= 0.01f;
            if(light.intensity <= 0)
            {
                textDemo.SetActive(true);
            }
        }   
    }

    private void OnTriggerEnter2D(Collider2D other) 
    {
        Ending = true;
    }
}