
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class SanteEnnemi : MonoBehaviour
{
    public MinuteurBombe minuteur;
    public int vieMaximale = 100;
    private int vieActuelle = 8;
    public bool chargerSceneVictoire = false;
public string nomSceneVictoire = "Victoire";

    // animation

    private FlashEnnemi flashEnnemi;

    public GameObject panneauDialogue;
    public TMPro.TMP_Text texteDialogue;

    [Header("Dialogue du boss")]
public bool estLeBoss = false;

    private void Awake()
    {
        flashEnnemi = GetComponent<FlashEnnemi>();
    }

    private void Start()
    {
        vieActuelle = vieMaximale;
    }

    public void RecevoirDegats(int degats)
    {
        vieActuelle -= degats;

        if (flashEnnemi != null)
        {
            flashEnnemi.JouerFlash();
        }

        Debug.Log("Vie de l'ennemi : " + vieActuelle);

        if (vieActuelle <= 0)
        {
            Mourir();
        }
    }

    private void Mourir()
    {
        Debug.Log("L'ennemi est vaincu !");

       NPCFollower poursuivant = GetComponent<NPCFollower>();

if (poursuivant != null)
{
    poursuivant.enabled = false;
}

UnityEngine.AI.NavMeshAgent agent =
    GetComponent<UnityEngine.AI.NavMeshAgent>();

if (agent != null)
{
    agent.isStopped = true;
    agent.ResetPath();
}

Animator anim = GetComponent<Animator>();

if (anim != null)
{
    anim.SetBool("Courir", false);
}

        if (panneauDialogue != null && texteDialogue != null)
{
    panneauDialogue.SetActive(true);

    if (estLeBoss)
{
    texteDialogue.text =
        "Tu es trop puissant, arrête ! C'est bon, tu as gagné, " +
        "et je ne mettrai plus de bombes sur cette ville...";
}
else
{
    texteDialogue.text =
        "Argh... Tu m'as eu! Mais il est déjà trop tard! " +
        "Mon boss avait prévu que quelqu'un tenterait de saboter son plan.";
}
}

        StartCoroutine(DisparaitreApresDialogue());
    }

    private IEnumerator DisparaitreApresDialogue()
{

    if (estLeBoss)
{
    yield return new WaitForSeconds(5f);

    if (panneauDialogue != null)
        panneauDialogue.SetActive(false);

    SceneManager.LoadScene("Victoire");
    yield break;
}
    // Partie 1 : attendre 4 secondes
    yield return new WaitForSeconds(4f);

    if (texteDialogue != null)
    {
        texteDialogue.text =
            "J'ai donc programmé un mécanisme de sécurité... " +
            "Dans 60 secondes, la bombe explosera! AHAHAHAHA! " +
            "Tu penses que tu peux l'arrêter ?";
    }

    // Partie 2 : attendre 4 secondes
    yield return new WaitForSeconds(4f);

    if (texteDialogue != null)
    {
        texteDialogue.text =
            "Écoute bien : du plus chaud au plus froid... " +
            "C'est tout ce que je peux dire!";
    }

    // Partie 3 : attendre 4 secondes
    yield return new WaitForSeconds(4f);

    // Faire disparaître le dialogue
    if (panneauDialogue != null)
    {
        panneauDialogue.SetActive(false);
    }

    // Démarrer le compte à rebours
    if (minuteur != null)
    {
        minuteur.DemarrerMinuteur();
    }

   if (chargerSceneVictoire)
{
    SceneManager.LoadScene(nomSceneVictoire);
    yield break;
}

Destroy(gameObject);
}
}
