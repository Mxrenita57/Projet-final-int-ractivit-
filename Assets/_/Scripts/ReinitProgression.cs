
using UnityEngine;

public class ReinitProgression : MonoBehaviour
{
    private void Start()
    {
        ProgressionJeu.Reinitialiser();
        Debug.Log("Nouvelle partie : progression réinitialisée.");
    }
}

