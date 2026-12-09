
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionBombeMetro : MonoBehaviour
{
    [Header("Détection")]
    public Camera cameraJoueur;
    public float distanceInteraction = 3f;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Ray rayon = cameraJoueur.ViewportPointToRay(
                new Vector3(0.5f, 0.5f, 0f)
            );

            RaycastHit hit;

            if (Physics.Raycast(rayon, out hit, distanceInteraction))
            {
                MiniJeuBombe2 bombe =
                    hit.collider.GetComponentInParent<MiniJeuBombe2>();

                if (bombe != null)
                {
                    bombe.Demarrer();
                }
            }
        }
    }
}
