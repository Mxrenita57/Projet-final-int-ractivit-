using UnityEngine;
using TMPro;
using System.Collections;

public class ArmeJoueur : MonoBehaviour
{
    public bool possedeArme = false;

    public GameObject modeleBaton;
    public GameObject texteRecompense;

    private void Start()
    {
        modeleBaton.SetActive(false);
        texteRecompense.SetActive(false);
    }

    public void DonnerArme()
    {
        if (possedeArme)
            return;

        possedeArme = true;
        modeleBaton.SetActive(true);

        texteRecompense.SetActive(true);

        StartCoroutine(CacherTexte());

        Debug.Log("BATON DE BASEBALL OBTENU !");
    }

    private IEnumerator CacherTexte()
    {
        yield return new WaitForSeconds(3f);
        texteRecompense.SetActive(false);
    }
}
