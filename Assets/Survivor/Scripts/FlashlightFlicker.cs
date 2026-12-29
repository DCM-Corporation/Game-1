using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlashlightFlicker : MonoBehaviour
{
    public Light2D flashlight;

    [Header("Configuración de Intensidad")]
    public float normalIntensity = 1.2f;
    public float minFlickerIntensity = 0.2f;

    [Header("Tiempos (en segundos)")]
    public float minTimeBetweenFlickers = 3f;
    public float maxTimeBetweenFlickers = 8f;
    public float flickerDuration = 0.08f;

    void Start()
    {
        if (flashlight == null)
            flashlight = GetComponent<Light2D>();

        if (flashlight != null)
        {
            normalIntensity = flashlight.intensity;
            StartCoroutine(FlickerRoutine());
        }
    }

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minTimeBetweenFlickers, maxTimeBetweenFlickers);
            yield return new WaitForSeconds(waitTime);

            int flickerCount = Random.Range(1, 4);
            for (int i = 0; i < flickerCount; i++)
            {
                flashlight.intensity = Random.Range(minFlickerIntensity, normalIntensity * 0.6f);
                yield return new WaitForSeconds(flickerDuration);

                flashlight.intensity = normalIntensity;
                yield return new WaitForSeconds(flickerDuration);
            }
        }
    }
}