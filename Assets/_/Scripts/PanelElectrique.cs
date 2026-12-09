
using UnityEngine;
using System.Collections;

public class PanelElectrique : MonoBehaviour
{
    [Header("État du panneau")]
    public bool defectueux = false;
    public bool repare = false;

    [Header("Voyant lumineux")]
    public Light voyant;

    [Header("Mini-jeu de réparation")]
    public MiniJeuInterrupteurs miniJeu;

[Header("Indice de combinaison")]
public bool panneauIndice = false;
public string indiceCombinaison;
public GestionIndicesCombinaison gestionnaireIndices;

    private Coroutine extinctionVoyant;

    public void Scanner()
    {
        if (voyant == null) return;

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

        if (panneauIndice && gestionnaireIndices != null)
{
    gestionnaireIndices.AfficherIndice(indiceCombinaison);
}

        if (extinctionVoyant != null)
            StopCoroutine(extinctionVoyant);

        extinctionVoyant = StartCoroutine(EteindreVoyant());
    }

    private IEnumerator EteindreVoyant()
    {
        yield return new WaitForSeconds(4f);

        voyant.enabled = false;
        extinctionVoyant = null;
    }

    public void DemarrerReparation()
    {
        if (!defectueux || repare) return;

        if (miniJeu != null)
            miniJeu.Demarrer();
        else
            Debug.LogError("Aucun mini-jeu assigné à ce panneau !");
    }

    public void MarquerRepare()
    {
        repare = true;

        if (voyant != null)
        {
            voyant.enabled = true;
            voyant.color = Color.green;

            if (extinctionVoyant != null)
                StopCoroutine(extinctionVoyant);

            extinctionVoyant = StartCoroutine(EteindreVoyant());
        }

        Debug.Log("PANNEAU RÉPARÉ AVEC SUCCÈS !");
    }
}




