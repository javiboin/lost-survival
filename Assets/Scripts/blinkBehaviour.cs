using UnityEngine;
using System.Collections;

public class blinkBehaviour : MonoBehaviour
{
[SerializeField] private float blinkInterval = 0.5f;

    private Light lightComponent;

    private void Awake()
    {
        lightComponent = GetComponent<Light>();
    }

    private void OnEnable()
    {
        StartCoroutine(BlinkCoroutine());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator BlinkCoroutine()
    {
        while (true)
        {
            lightComponent.enabled = !lightComponent.enabled;
            yield return new WaitForSeconds(blinkInterval);
        }
    }
}
