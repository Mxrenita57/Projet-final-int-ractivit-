
using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MiniJeuBombe : MonoBehaviour
{
    [Header("Textes")]
    public TMP_Text texteResultat;

    [Header("Boutons")]
    public Button boutonRouge;
    public Button boutonJaune;
    public Button boutonBleu;

    [Header("Minuteur")]
    public MinuteurBombe minuteur;

    [Header("Scène suivante")]
    public string sceneSuivante = "Scène02";

    private int nombreCablesSelectionnes = 0;

    private string premierCable = "";
    private string deuxiemeCable = "";
    private string troisiemeCable = "";

    private bool termine = false;

    public void ChoisirRouge()
    {
        SelectionnerCable("Rouge", boutonRouge);
    }

    public void ChoisirJaune()
    {
        SelectionnerCable("Jaune", boutonJaune);
    }

    public void ChoisirBleu()
    {
        SelectionnerCable("Bleu", boutonBleu);
    }

    private void SelectionnerCable(string couleur, Button bouton)
    {
        if (termine || bouton == null || !bouton.gameObject.activeSelf)
            return;

        bouton.gameObject.SetActive(false);

        nombreCablesSelectionnes++;

        if (nombreCablesSelectionnes == 1)
        {
            premierCable = couleur;
            texteResultat.text =
                "Premier câble sélectionné : " + couleur;
        }
        else if (nombreCablesSelectionnes == 2)
        {
            deuxiemeCable = couleur;
            texteResultat.text =
                "Deuxième câble sélectionné : " + couleur;
        }
        else if (nombreCablesSelectionnes == 3)
        {
            troisiemeCable = couleur;
            texteResultat.text =
                "Troisième câble sélectionné : " + couleur;

            VerifierCombinaison();
        }
    }

    private void VerifierCombinaison()
    {
        termine = true;

        if (premierCable == "Rouge" &&
            deuxiemeCable == "Jaune" &&
            troisiemeCable == "Bleu")
        {
            Reussite();
        }
        else
        {
            Echec();
        }
    }

    private void Reussite()
{
    ProgressionJeu.ObtenirAnalyseur();
    Debug.Log("RÉCOMPENSE ATTRIBUÉE : " + ProgressionJeu.analyseurObtenu);

    texteResultat.text =
        "BRAVO ! Tu as désamorcé la bombe ! " +
        "Nouvel équipement obtenu : Analyseur électrique !";

    if (minuteur != null)
    {
        minuteur.ArreterMinuteur();
    }

    StartCoroutine(ChargerSceneSuivante());
}

    private void Echec()
    {
        if (minuteur != null)
        {
            minuteur.ArreterMinuteur();
        }

        SceneManager.LoadScene("Échec");
    }

    private IEnumerator ChargerSceneSuivante()
    {
        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene(sceneSuivante);
    }
}

