
using UnityEngine;

public class GestionnaireMusique : MonoBehaviour
{
    private static GestionnaireMusique instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}

