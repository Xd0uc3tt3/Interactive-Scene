using UnityEngine;

public class SkyboxSwapTrigger : MonoBehaviour
{
    public Material newSkybox;
    private Material originalSkybox;

    void Start()
    {
        originalSkybox = RenderSettings.skybox;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (newSkybox != null)
            {
                RenderSettings.skybox = newSkybox;
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            RenderSettings.skybox = originalSkybox;
        }
    }
}

