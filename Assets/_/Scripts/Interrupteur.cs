
using UnityEngine;

public class Interrupteur : MonoBehaviour
{
    [Header("Positions de l'interrupteur")]
    public Vector3 positionOFF;
    public Vector3 positionON;

    [Header("État")]
    public bool estON = false;

    [HideInInspector]
    public MiniJeuInterrupteurs gestionnaire;

    private void Start()
    {
        // L'interrupteur commence en position OFF.
        estON = false;
        transform.localPosition = positionOFF;
    }

    public void ChangerEtat()
    {
        estON = !estON;

        if (estON)
        {
            transform.localPosition = positionON;
        }
        else
        {
            transform.localPosition = positionOFF;
        }

        Debug.Log(gameObject.name + " : "
            + (estON ? "ON" : "OFF"));
    }
}

