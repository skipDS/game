using UnityEngine;

public class Gate : MonoBehaviour
{
    public Animator animWell;
    public Animator animGate;

    public void Starting()
    {
        animWell.SetTrigger("Start");
        animGate.SetTrigger("GetUp");
    }
}
