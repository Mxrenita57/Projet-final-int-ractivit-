
using UnityEngine;

public class PanelElectrique : MonoBehaviour
{
    [Header("État du panneau")]
    public bool defectueux = false;
    public bool repare = false;

    [Header("Voyant lumineux")]
    public Light voyant;

    [Header("Mini-jeu de réparation")]
    public MiniJeuInterrupteurs miniJeu;

    public void Scanner()
    {
        if (voyant == null)
            return;

        voyant.enabled = true;

        if (repare)
        {
            voyant.color = Color.green;
            Debug.Log("Panneau déjà réparé !");
        }
        else if (defectueux)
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

    public void DemarrerReparation()
    {
        if (!defectueux || repare)
            return;

        if (miniJeu != null)
        {
            miniJeu.Demarrer();
        }
        else
        {
            Debug.LogError(
                "Aucun mini-jeu assigné à ce panneau !"
            );
        }
    }

    public void MarquerRepare()
    {
        repare = true;

        if (voyant != null)
        {
            voyant.enabled = true;
            voyant.color = Color.green;
        }

        Debug.Log("PANNEAU RÉPARÉ AVEC SUCCÈS !");
    }
}



