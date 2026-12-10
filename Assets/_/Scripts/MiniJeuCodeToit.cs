
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class MiniJeuCodeToit : MonoBehaviour
{
    [Header("Camera du joueur")]
    public Camera cameraJoueur;
    public float distanceInteraction = 10f;

    [Header("Colliders des boutons")]
    public Collider boutonRouge;
    public Collider boutonBleu;
    public Collider boutonVert;
    public Collider boutonJaune;

    [Header("Voyants lumineux")]
    public Light voyantRouge;
    public Light voyantBleu;
    public Light voyantVert;
    public Light voyantJaune;

    [Header("Porte")]
    public Transform pivotPorte;
    public float angleOuverture = 90f;
    public float vitesseOuverture = 90f;

    [Header("Récompense")]
public ArmeJoueur armeJoueur;

    private int etapeActuelle = 0;
    private bool combinaisonReussie = false;

    private Quaternion rotationInitiale;
    private Quaternion rotationFinale;

    private void Start()
    {
        EteindreVoyants();

        if (pivotPorte != null)
        {
            rotationInitiale = pivotPorte.localRotation;

            rotationFinale = rotationInitiale *
                Quaternion.Euler(0f, angleOuverture, 0f);
        }
    }

   private void Update()
{
    if (combinaisonReussie)
        return;

    if (Mouse.current != null &&
        Mouse.current.leftButton.wasPressedThisFrame)
    {
        VerifierBouton();
    }
}

    private void VerifierBouton()
    {
        if (cameraJoueur == null)
            return;

       Vector2 positionSouris = Mouse.current.position.ReadValue();

Ray rayon = cameraJoueur.ScreenPointToRay(positionSouris);

        if (Physics.Raycast(
            rayon,
            out RaycastHit hit,
            distanceInteraction))
        {
            Collider bouton = hit.collider;

            if (bouton == boutonRouge)
                SelectionnerBouton(0);

            else if (bouton == boutonBleu)
                SelectionnerBouton(1);

            else if (bouton == boutonVert)
                SelectionnerBouton(2);

            else if (bouton == boutonJaune)
                SelectionnerBouton(3);
        }
    }

    private void SelectionnerBouton(int couleur)
{
    
    AllumerVoyant(couleur);

    
    if (couleur == etapeActuelle)
    {
        etapeActuelle++;

        if (etapeActuelle == 4)
{
    combinaisonReussie = true;

    if (armeJoueur != null)
        armeJoueur.DonnerArme();

    Debug.Log("COMBINAISON CORRECTE ! ARME OBTENUE !");
    StartCoroutine(OuvrirPorte());
}
    }
    else
    {
        Debug.Log("MAUVAISE COMBINAISON ! RECOMMENCEZ.");
        etapeActuelle = 0;
    }
}

    private void AllumerVoyant(int couleur)
{
    Light voyant = null;

    if (couleur == 0) voyant = voyantRouge;
    if (couleur == 1) voyant = voyantBleu;
    if (couleur == 2) voyant = voyantVert;
    if (couleur == 3) voyant = voyantJaune;

    if (voyant != null)
    {
        voyant.intensity = 5f;
        StartCoroutine(EteindreVoyantApresDelai(voyant));
    }
}

private IEnumerator EteindreVoyantApresDelai(Light voyant)
{
    yield return new WaitForSeconds(1f);
    voyant.intensity = 0f;
}

    private void EteindreVoyants()
    {
        if (voyantRouge != null) voyantRouge.intensity = 0f;
        if (voyantBleu != null) voyantBleu.intensity = 0f;
        if (voyantVert != null) voyantVert.intensity = 0f;
        if (voyantJaune != null) voyantJaune.intensity = 0f;
    }

    private IEnumerator OuvrirPorte()
    {
        while (Quaternion.Angle(
            pivotPorte.localRotation,
            rotationFinale) > 0.1f)
        {
            pivotPorte.localRotation = Quaternion.RotateTowards(
                pivotPorte.localRotation,
                rotationFinale,
                vitesseOuverture * Time.deltaTime
            );

            yield return null;
        }

        pivotPorte.localRotation = rotationFinale;
    }
}

