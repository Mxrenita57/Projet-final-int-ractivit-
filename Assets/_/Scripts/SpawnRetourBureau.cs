using UnityEngine;

public class SpawnRetourBureau : MonoBehaviour
{
    private void Start()
    {
        string nomPoint = null;

        if (RetourScene1.retourDepuisBureau)
        {
            nomPoint = "PointRetourBureau";
            RetourScene1.retourDepuisBureau = false;
        }
        else if (RetourScene1.retourDepuisToit)
        {
            nomPoint = "PointRetourToit";
            RetourScene1.retourDepuisToit = false;
        }

        if (nomPoint == null)
            return;

        GameObject point = GameObject.Find(nomPoint);

        if (point != null)
        {
            CharacterController controleur =
                GetComponentInChildren<CharacterController>();

            if (controleur != null)
                controleur.enabled = false;

            transform.position = point.transform.position;
            transform.rotation = point.transform.rotation;

            if (controleur != null)
                controleur.enabled = true;

            Debug.Log("Joueur replacé au point : " + nomPoint);
        }
        else
        {
            Debug.LogError(nomPoint + " introuvable !");
        }
    }
}
