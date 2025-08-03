using UnityEngine;
using System.Collections.Generic;

public class keyCollector : MonoBehaviour
{
    public Transform keyFollowOrigin;
    public float spacing = 0.5f;
    public float followSpeed = 5f;
    public float bobHeight = 0.25f;
    public float bobSpeed = 3f;

    private List<GameObject> collectedKeys = new List<GameObject>();
    private List<float> bobOffsets = new List<float>();

    private keyUIManager keyUIManager;

    public int KeyCount => collectedKeys.Count;

    void Start()
    {
        keyUIManager = FindAnyObjectByType<keyUIManager>();
        if (keyUIManager == null)
            Debug.LogWarning("KeyUIManager not found in the scene.");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key") && !collectedKeys.Contains(other.gameObject))
        {
            GameObject key = other.gameObject;
            collectedKeys.Add(key);
            bobOffsets.Add(Random.Range(0f, 2f * Mathf.PI));

            if (key.TryGetComponent(out Collider col))
                col.enabled = false;
            if (key.TryGetComponent(out Rigidbody rb))
                Destroy(rb);

            if (keyUIManager != null)
                keyUIManager.AddKeyIcon();
        }

        if (other.CompareTag("Chest"))
        {
            Chest chest = other.GetComponent<Chest>();
            if (chest != null && KeyCount >= chest.requiredKeys)
            {
                chest.TryOpen();
                RemoveKeys(chest.requiredKeys);
            }
        }
    }

    void Update()
    {
        for (int i = 0; i < collectedKeys.Count; i++)
        {
            GameObject key = collectedKeys[i];
            if (key == null) continue;

            Vector3 offset = -keyFollowOrigin.forward * spacing * (i + 1);
            Vector3 targetPos = keyFollowOrigin.position + offset;

            float bobY = Mathf.Sin(Time.time * bobSpeed + bobOffsets[i]) * bobHeight;
            targetPos.y += bobY;

            key.transform.position = Vector3.Lerp(
                key.transform.position,
                targetPos,
                Time.deltaTime * followSpeed
            );
        }
    }

    public void RemoveKeys(int count)
    {
        int toRemove = Mathf.Min(count, collectedKeys.Count);
        for (int i = 0; i < toRemove; i++)
        {
            Destroy(collectedKeys[0]);
            collectedKeys.RemoveAt(0);
            bobOffsets.RemoveAt(0);

            if (keyUIManager != null)
                keyUIManager.RemoveKeyIcon();
        }
    }
}
