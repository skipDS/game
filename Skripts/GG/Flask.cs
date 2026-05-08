using UnityEngine;
using TMPro;

public class Flask : MonoBehaviour
{
    public Health hp;
    public int FlaskNow;
    public TextMeshProUGUI FlaskText;

    private void Start()
    {
        FlaskNow = 3;
        UpdateText();       
    }
    private void Update() 
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if(hp.HpNow != 3)
            {
                if(FlaskNow > 0)
                {
                    FlaskNow -= 1;
                    hp.GetHeal();
                    UpdateText();
                }
            }
            
            
        } 
    }

    public void UpdateText()
    {
        FlaskText.text = "X " + FlaskNow.ToString();
    }
    
}
