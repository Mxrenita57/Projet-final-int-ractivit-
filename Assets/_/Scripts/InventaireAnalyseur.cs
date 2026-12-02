
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventaireAnalyseur : MonoBehaviour
{
    public GameObject emplacementAnalyseur;
    public TMP_Text nomObjet;

    private void Start()
    {
        ActualiserInventaire();
    }

    private void Update()
    {
        ActualiserInventaire();
    }

    private void ActualiserInventaire()
    {
        bool obtenu = ProgressionJeu.analyseurObtenu;

        if (emplacementAnalyseur != null)
            emplacementAnalyseur.SetActive(obtenu);

        if (nomObjet != null)
            nomObjet.gameObject.SetActive(obtenu);
    }
}

