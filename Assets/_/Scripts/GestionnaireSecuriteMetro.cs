
using UnityEngine;

public class GestionSecuriteMetro : MonoBehaviour
{
    [Header("Panneau défectueux")]
    public PanelElectrique panneauDefectueux;

    [Header("Portes coulissantes")]
    public Transform porteGauche;
    public Transform porteDroite;

    [Header("Paramètres d'ouverture")]
    public float distanceOuverture = 4f;
    public float vitesseOuverture = 2f;

    [Header("Son des portes")]
    public AudioSource sourceAudio;
    public AudioClip sonOuverture;

    private Vector3 positionInitialeGauche;
    private Vector3 positionInitialeDroite;

    private Vector3 positionFinaleGauche;
    private Vector3 positionFinaleDroite;

    private bool portesDeverrouillees = false;

    private void Start()
    {
        if (panneauDefectueux == null ||
            porteGauche == null || porteDroite == null)
        {
            Debug.LogError("Références manquantes dans GestionSecuriteMetro !");
            enabled = false;
            return;
        }

        positionInitialeGauche = porteGauche.localPosition;
        positionInitialeDroite = porteDroite.localPosition;

        positionFinaleGauche =
            positionInitialeGauche + Vector3.left * distanceOuverture;

        positionFinaleDroite =
            positionInitialeDroite + Vector3.right * distanceOuverture;
    }

    private void Update()
    {
        if (!portesDeverrouillees && panneauDefectueux.repare)
        {
            portesDeverrouillees = true;

            Debug.Log("PANNEAU RÉPARÉ : PORTES DÉVERROUILLÉES !");

            if (sourceAudio != null && sonOuverture != null)
            {
                sourceAudio.PlayOneShot(sonOuverture);
            }
        }

        if (portesDeverrouillees)
        {
            porteGauche.localPosition = Vector3.MoveTowards(
                porteGauche.localPosition,
                positionFinaleGauche,
                vitesseOuverture * Time.deltaTime
            );

            porteDroite.localPosition = Vector3.MoveTowards(
                porteDroite.localPosition,
                positionFinaleDroite,
                vitesseOuverture * Time.deltaTime
            );
        }
    }
}


