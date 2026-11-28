
using UnityEngine;

public class GestionnaireRuelle : MonoBehaviour
{
    public GameObject brouillardRuelle;
    public GameObject blocageRuelle;

    private void Start()
    {
        bool bureauVisite = ProgressionJeu.bureauVisite;

        brouillardRuelle.SetActive(!bureauVisite);
        blocageRuelle.SetActive(!bureauVisite);

        if (bureauVisite)
        {
            Debug.Log("La ruelle est maintenant accessible !");
        }
        else
        {
            Debug.Log("La ruelle est encore bloquée.");
        }
    }
}

