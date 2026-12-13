using System.Collections;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    [Header("Effects")]
    public GameObject particleEffectPrefab;
    public float shrinkDuration = 0.3f;

    [Header("Motion Settings")]
    public float rotationSpeed = 0f;
    public float bobbingAmount = 0f;
    public float bobbingSpeed = 0f;

    private Vector3 startPosition;
    private float timer;
    private bool collected;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (collected) return;

        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        timer += Time.deltaTime * bobbingSpeed;
        float newY = startPosition.y + Mathf.Sin(timer) * bobbingAmount;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    public void Collect()
    {
        if (collected)
            return;

        collected = true;
        gameObject.layer = 0;

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        if (particleEffectPrefab != null)
            Instantiate(particleEffectPrefab, transform.position, Quaternion.identity);

        StartCoroutine(AnimarColeta());
    }

    private IEnumerator AnimarColeta()
    {
        Vector3 escalaInicial = transform.localScale;
        float tempo = 0f;

        while (tempo < shrinkDuration)
        {
            tempo += Time.deltaTime;
            float t = tempo / shrinkDuration;
            transform.localScale = Vector3.Lerp(escalaInicial, Vector3.zero, t);
            transform.Rotate(Vector3.up, 720f * Time.deltaTime, Space.World);
            yield return null;
        }

        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            Collect();
    }
}