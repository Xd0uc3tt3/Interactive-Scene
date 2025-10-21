using UnityEngine;

public class TriggerDrop : MonoBehaviour
{
    public GameObject objectToHide;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (objectToHide != null)
            {
                objectToHide.SetActive(false);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (objectToHide != null)
            {
                objectToHide.SetActive(true);
            }
        }
    }
}
