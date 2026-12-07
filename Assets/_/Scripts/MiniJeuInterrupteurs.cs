
using UnityEngine;
using UnityEngine.InputSystem;

public class MiniJeuInterrupteurs : MonoBehaviour
{
    [Header("Caméra du joueur")]
    public Camera cameraJoueur;

    [Header("Panneau électrique")]
    public PanelElectrique panneau;

    [Header("Les cinq interrupteurs")]
    public Interrupteur[] interrupteurs;

    [Header("Mini-jeu")]
    public float distanceClic = 5f;

    [Header("Curseur")]
public GameObject curseurMiniJeu;

    private bool miniJeuActif = false;

    private bool[] combinaisonCorrecte =
    {
        false, true, false, false, true
    };

    private void Start()
    {
        foreach (Interrupteur interrupteur in interrupteurs)
        {
            if (interrupteur != null)
            {
                interrupteur.gestionnaire = this;
            }
        }
    }

    public void Demarrer()
{
Cursor.visible = false;

    if (panneau == null || panneau.repare)
        return;

    miniJeuActif = true;

    if (curseurMiniJeu != null)
        curseurMiniJeu.SetActive(true);

    Debug.Log("MINI-JEU DES INTERRUPTEURS COMMENCÉ !");
    Debug.Log("Vise les interrupteurs et clique pour les changer.");
}

    private void Update()
    {
        if (!miniJeuActif)
            return;

        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            CliquerInterrupteur();
        }
    }

    private void CliquerInterrupteur()
    {
        if (cameraJoueur == null)
        {
            Debug.LogError("Caméra non assignée !");
            return;
        }

       Vector2 positionSouris = Mouse.current.position.ReadValue();

Ray rayon = cameraJoueur.ScreenPointToRay(positionSouris);

        RaycastHit[] impacts = Physics.RaycastAll(
            rayon,
            distanceClic
        );

        Debug.Log("Nombre d'objets détectés : " + impacts.Length);

        foreach (RaycastHit impact in impacts)
        {
            Debug.Log("Objet détecté : " + impact.collider.name);

            Interrupteur interrupteur =
                impact.collider.GetComponentInParent<Interrupteur>();

            if (interrupteur != null &&
                interrupteur.gestionnaire == this)
            {
                interrupteur.ChangerEtat();
                VerifierCombinaison();
                return;
            }
        }

        Debug.Log("Aucun interrupteur détecté !");
    }

    private void VerifierCombinaison()
    {
        if (interrupteurs.Length != combinaisonCorrecte.Length)
            return;

        for (int i = 0; i < interrupteurs.Length; i++)
        {
            if (interrupteurs[i] == null)
                return;

            if (interrupteurs[i].estON != combinaisonCorrecte[i])
                return;
        }

        ReparationReussie();
    }

    private void ReparationReussie()
{
    Cursor.visible = true;
    miniJeuActif = false;

    if (curseurMiniJeu != null)
        curseurMiniJeu.SetActive(false);

    Debug.Log("BRAVO ! LE PANNEAU EST RÉPARÉ !");

    panneau.MarquerRepare();
}

private void MettreAJourCurseur()
{
    if (curseurMiniJeu == null)
        return;

    RectTransform curseur =
        curseurMiniJeu.GetComponent<RectTransform>();

    if (curseur != null)
    {
        curseur.position =
            Mouse.current.position.ReadValue();
    }
}
}


