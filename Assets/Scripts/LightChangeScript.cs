using UnityEngine;

public class LightChangeScript : MonoBehaviour
{
    public Light targetLight;
    public Color triggeredColor = Color.red;
    private Color originalColor;

    void Start()
    {
        if (targetLight != null)
            originalColor = targetLight.color;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetLight.color = triggeredColor;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetLight.color = originalColor;
        }
    }
}

