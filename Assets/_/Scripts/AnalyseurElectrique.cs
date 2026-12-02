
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

    private void Update()
    {
        if (!ProgressionJeu.analyseurObtenu)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            ScannerDevantJoueur();
        }
    }

    private void ScannerDevantJoueur()
    {
        Ray rayon = cameraJoueur.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        RaycastHit impact;

        if (Physics.Raycast(rayon, out impact, distanceScan))
        {
            PanelElectrique panneau =
                impact.collider.GetComponentInParent<PanelElectrique>();

            if (panneau != null)
            {
                panneau.Scanner();

                if (messageAnalyseur != null)
                {
                    if (panneau.defectueux)
                    {
                        messageAnalyseur.text =
                            "ANOMALIE DÉTECTÉE !";
                    }
                    else
                    {
                        messageAnalyseur.text =
                            "Aucune anomalie détectée.";
                    }
                }

                return;
            }
        }

        if (messageAnalyseur != null)
        {
            messageAnalyseur.text =
                "Aucun panneau détecté.";
        }
    }
}

