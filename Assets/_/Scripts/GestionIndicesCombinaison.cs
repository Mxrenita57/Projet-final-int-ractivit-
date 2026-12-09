
using UnityEngine;
using TMPro;
using System.Collections;

public class GestionIndicesCombinaison : MonoBehaviour
{
    [Header("Interface des indices")]
    public GameObject panelIndice;
    public TMP_Text texteIndice;

    private Coroutine coroutineIndice;

    private void Start()
    {
        panelIndice.SetActive(false);
    }

    public void AfficherIndice(string indice)
    {
        if (panelIndice == null || texteIndice == null)
        {
            Debug.LogError("Les références du gestionnaire d'indices sont manquantes !");
            return;
        }

        if (coroutineIndice != null)
        {
            StopCoroutine(coroutineIndice);
        }

        texteIndice.text = indice;
        panelIndice.SetActive(true);

        coroutineIndice = StartCoroutine(CacherIndice());
    }

    private IEnumerator CacherIndice()
    {
        yield return new WaitForSeconds(2f);

        panelIndice.SetActive(false);
        coroutineIndice = null;
    }
}

