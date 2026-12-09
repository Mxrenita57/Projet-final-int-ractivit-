
using UnityEngine;

public class ZoneCurseurToit : MonoBehaviour
{
    public GameObject curseur;

    private void Start()
    {
        curseur.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.CompareTag("Player"))
        {
            curseur.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.root.CompareTag("Player"))
        {
            curseur.SetActive(false);
        }
    }
}

