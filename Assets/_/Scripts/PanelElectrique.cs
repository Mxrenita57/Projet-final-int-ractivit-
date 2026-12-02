
using UnityEngine;

public class PanelElectrique : MonoBehaviour
{
    [Header("État du panneau")]
    public bool defectueux = false;

    [Header("Voyant lumineux")]
    public Light voyant;

    public void Scanner()
    {
        if (voyant == null)
            return;

        voyant.enabled = true;

        if (defectueux)
        {
            voyant.color = Color.red;
            Debug.Log("ANOMALIE DÉTECTÉE !");
        }
        else
        {
            voyant.color = Color.green;
            Debug.Log("Aucune anomalie détectée.");
        }
    }
}

