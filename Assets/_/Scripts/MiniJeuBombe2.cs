
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using StarterAssets;

public class MiniJeuBombe2 : MonoBehaviour
{
    [Header("Interface")]
    public GameObject canvasBombe;
    public RectTransform barreSignal;
    public RectTransform zoneCentrale;
    public RectTransform curseurSignal;
    public TMP_Text texteTemps;
    public TMP_Text texteInstruction;

    [Header("Joueur")]
    public FirstPersonController playerController;

    [Header("Parametres")]
    public float vitesseCurseur = 600f;
    public float dureeArret = 0.35f;
    public int reussitesNecessaires = 10;

    private float direction = 1f;
    private float pauseRestante = 0f;
    private float limiteCurseur;

    private int reussites = 0;

    private bool miniJeuActif = false;
    private bool desamorcee = false;

    private void Start()
    {
        canvasBombe.SetActive(false);

        limiteCurseur =
            (barreSignal.rect.width - curseurSignal.rect.width) / 2f;
    }

    private void Update()
    {
        if (!miniJeuActif || desamorcee)
            return;

        GererTouches();
        DeplacerCurseur();
    }

    public void Demarrer()
    {
        if (desamorcee || miniJeuActif)
            return;

        miniJeuActif = true;
        reussites = 0;
        pauseRestante = 0f;
        direction = 1f;

        curseurSignal.anchoredPosition = Vector2.zero;

        canvasBombe.SetActive(true);

        if (playerController != null)
            playerController.enabled = false;

        texteInstruction.text =
            "Appuyez sur ESPACE pour arrêter le curseur au centre !";

        ActualiserCompteur();
    }

    private void GererTouches()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (pauseRestante > 0f)
                return;

            VerifierPrecision();
        }
    }

    private void VerifierPrecision()
    {
        float positionCurseur =
            Mathf.Abs(curseurSignal.anchoredPosition.x);

        float largeurZone = zoneCentrale.rect.width / 2f;

        if (positionCurseur <= largeurZone)
        {
            reussites++;

            pauseRestante = dureeArret;

            texteInstruction.text = "PARFAIT";

            ActualiserCompteur();

            if (reussites >= reussitesNecessaires)
            {
                DesamorcerBombe();
            }
        }
        else
        {
            reussites = 0;

            texteInstruction.text =
                "ERREUR! Essaye encore";

            ActualiserCompteur();
        }
    }

    private void DeplacerCurseur()
    {
        if (pauseRestante > 0f)
        {
            pauseRestante -= Time.deltaTime;
            return;
        }

        Vector2 position = curseurSignal.anchoredPosition;

        position.x += direction * vitesseCurseur * Time.deltaTime;

        if (position.x >= limiteCurseur)
        {
            position.x = limiteCurseur;
            direction = -1f;
        }
        else if (position.x <= -limiteCurseur)
        {
            position.x = -limiteCurseur;
            direction = 1f;
        }

        curseurSignal.anchoredPosition = position;
    }

    private void ActualiserCompteur()
    {
        texteTemps.text =
            "Réussites : " + reussites +
            " / " + reussitesNecessaires;
    }

    private void DesamorcerBombe()
    {
        desamorcee = true;
        miniJeuActif = false;

        texteInstruction.text = "BOMBE DÉSAMORCÉE !";

        StartCoroutine(FermerMiniJeu());
    }

    private IEnumerator FermerMiniJeu()
    {
        yield return new WaitForSeconds(2f);

        canvasBombe.SetActive(false);

        if (playerController != null)
            playerController.enabled = true;
    }

    public bool EstDesamorcee()
    {
        return desamorcee;
    }
}


