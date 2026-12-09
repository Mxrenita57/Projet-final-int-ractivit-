using UnityEngine;
using UnityEngine.SceneManagement;

public class RetourScene1 : MonoBehaviour
{
    public static bool retourDepuisBureau = false;
    public static bool retourDepuisToit = false;

    public enum Destination
    {
        Bureau,
        Toit
    }

    public Destination destination;

    private bool retourEffectue = false;

    private void OnTriggerEnter(Collider other)
    {
        if (retourEffectue)
            return;

        if (other.transform.root.CompareTag("Player"))
        {
            retourEffectue = true;

            if (destination == Destination.Bureau)
                retourDepuisBureau = true;

            if (destination == Destination.Toit)
                retourDepuisToit = true;

            SceneManager.LoadScene("Scène01");
        }
    }
}







