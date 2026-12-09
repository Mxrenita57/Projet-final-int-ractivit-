
using UnityEngine;
using System.Collections;

public class PorteMaintenance : MonoBehaviour
{
    [Header("Ouverture")]
    public float angleOuverture = 25f;
    public float vitesseOuverture = 1f;

    [Header("Son")]
    public AudioSource sourceAudio;
    public AudioClip sonOuverture;

    private Quaternion rotationInitiale;
    private Quaternion rotationFinale;

    private bool porteOuverte = false;

    private void Start()
    {
        rotationInitiale = transform.localRotation;

        rotationFinale = rotationInitiale *
            Quaternion.Euler(0f, angleOuverture, 0f);
    }

    public void OuvrirPorte()
    {
        if (porteOuverte)
            return;

        porteOuverte = true;

        if (sourceAudio != null && sonOuverture != null)
        {
            sourceAudio.PlayOneShot(sonOuverture);
        }

        StartCoroutine(AnimationOuverture());
    }

    private IEnumerator AnimationOuverture()
    {
        while (Quaternion.Angle(
            transform.localRotation, rotationFinale) > 0.1f)
        {
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                rotationFinale,
                vitesseOuverture * Time.deltaTime
            );

            yield return null;
        }

        transform.localRotation = rotationFinale;
    }
}

