
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionPanneauElectrique : MonoBehaviour
{
    [Header("Caméra du joueur")]
    public Camera cameraJoueur;

    [Header("Distance d'interaction")]
    public float distanceInteraction = 4f;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            ChercherPanneau();
        }
    }

    private void ChercherPanneau()
    {
        if (cameraJoueur == null)
            return;

        Ray rayon = cameraJoueur.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        RaycastHit impact;

        if (Physics.Raycast(
            rayon,
            out impact,
            distanceInteraction))
        {
            PanelElectrique panneau =
                impact.collider.GetComponentInParent<PanelElectrique>();

            if (panneau != null)
            {
                panneau.DemarrerReparation();
            }
        }
    }
}

