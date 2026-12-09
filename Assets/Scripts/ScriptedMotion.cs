using UnityEngine;

public sealed class ScriptedMotion : MonoBehaviour
{
    [SerializeField, Min(0f)] private float amplitude = 0.35f;
    [SerializeField, Min(0.1f)] private float period = 2.6f;
    [SerializeField] private float degreesPerSecond = 58f;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private float elapsed;

    private void Awake()
    {
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float height = Mathf.Sin(elapsed * (2f * Mathf.PI / period)) * amplitude;
        transform.localPosition = startPosition + Vector3.up * height;
        transform.localRotation = Quaternion.AngleAxis(elapsed * degreesPerSecond, Vector3.up) * startRotation;
    }
}
