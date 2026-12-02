
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class AnalyseurElectrique : MonoBehaviour
{
    [Header("Caméra du joueur")]
    public Camera cameraJoueur;

    [Header("Paramètres du scan")]
    public float distanceScan = 5f;

    [Header("Message à l'écran")]
    public TMP_Text messageAnalyseur;

    private void Start()
    {
        Debug.Log("ARRIVÉE AU MÉTRO : Analyseur obtenu = "
            + ProgressionJeu.analyseurObtenu);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            Debug.Log("TOUCHE Q DÉTECTÉE !");

            if (!ProgressionJeu.analyseurObtenu)
            {
                Debug.Log("ERREUR : Analyseur non obtenu.");
                return;
            }

            ScannerDevantJoueur();
        }
    }

    private void ScannerDevantJoueur()
    {
        if (cameraJoueur == null)
        {
            Debug.LogError("ERREUR : Aucune caméra assignée !");
            return;
        }

        Ray rayon = cameraJoueur.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        RaycastHit impact;

        if (Physics.Raycast(rayon, out impact, distanceScan))
        {
            Debug.Log("OBJET TOUCHÉ : " + impact.collider.name);

            PanelElectrique panneau =
                impact.collider.GetComponentInParent<PanelElectrique>();

            if (panneau != null)
            {
                panneau.Scanner();

                if (messageAnalyseur != null)
                {
                    messageAnalyseur.text = panneau.defectueux
                        ? "ANOMALIE DÉTECTÉE !"
                        : "Aucune anomalie détectée.";
                }

                return;
            }

            Debug.Log("Cet objet n'a pas de PanelElectrique.");
        }
        else
        {
            Debug.Log("Le rayon ne touche aucun objet.");
        }

        if (messageAnalyseur != null)
        {
            messageAnalyseur.text = "Aucun panneau détecté.";
        }
    }
}


