using UnityEngine;
using System.Collections.Generic;

public class modelManager : MonoBehaviour
{
    [Header("Bee Settings")]
    public SkinnedMeshRenderer beeRenderer;
    public string beeBlendShape = "Fly";
    public float beeSpeed = 50f;

    [Header("Slime Settings")]
    public string slimeBlendShape1 = "Squash";
    public string slimeBlendShape2 = "Stretch";
    public float slimeSpeed = 30f;

    [Header("Key Bobbing Settings")]
    public float bobHeight = 0.25f;
    public float bobSpeed = 2f;
    public float rotateSpeed = 45f;

    [Header("Trophy Bobbing Settings")]
    public float trophyBobHeight = 0.25f;
    public float trophyBobSpeed = 1.5f;
    public float trophyRotateSpeed = 30f;

    private Transform[] keyTransforms;
    private Vector3[] keyStartPositions;

    private List<Transform> trophyTransforms = new List<Transform>();
    private List<Vector3> trophyStartPositions = new List<Vector3>();

    private int beeBlendShapeIndex;
    private float beeWeight = 0f;
    private bool beeIncreasing = true;

    // Slime
    private List<SkinnedMeshRenderer> slimeRenderers = new List<SkinnedMeshRenderer>();
    private int slimeBlendShapeIndex1;
    private int slimeBlendShapeIndex2;
    private float slimeWeight = 0f;
    private bool slimeIncreasing = true;

    void Start()
    {
        // Bee blend shape
        beeBlendShapeIndex = beeRenderer.sharedMesh.GetBlendShapeIndex(beeBlendShape);
        if (beeBlendShapeIndex == -1)
            Debug.LogError("Bee blend shape 'Fly' not found.");

        // Find slimes
        GameObject[] slimes = GameObject.FindGameObjectsWithTag("Slime");
        foreach (GameObject slime in slimes)
        {
            SkinnedMeshRenderer renderer = slime.GetComponentInChildren<SkinnedMeshRenderer>();
            if (renderer != null)
            {
                int index1 = renderer.sharedMesh.GetBlendShapeIndex(slimeBlendShape1);
                int index2 = renderer.sharedMesh.GetBlendShapeIndex(slimeBlendShape2);
                if (index1 != -1 && index2 != -1)
                    slimeRenderers.Add(renderer);
                else
                    Debug.LogWarning($"Slime missing blend shapes on {slime.name}.");
            }
        }

        if (slimeRenderers.Count > 0)
        {
            slimeBlendShapeIndex1 = slimeRenderers[0].sharedMesh.GetBlendShapeIndex(slimeBlendShape1);
            slimeBlendShapeIndex2 = slimeRenderers[0].sharedMesh.GetBlendShapeIndex(slimeBlendShape2);
        }

        // Find keys
        GameObject[] keyObjects = GameObject.FindGameObjectsWithTag("Key");
        keyTransforms = new Transform[keyObjects.Length];
        keyStartPositions = new Vector3[keyObjects.Length];
        for (int i = 0; i < keyObjects.Length; i++)
        {
            keyTransforms[i] = keyObjects[i].transform;
            keyStartPositions[i] = keyTransforms[i].position;
        }

        // Find trophies
        GameObject[] trophyObjects = GameObject.FindGameObjectsWithTag("Trophy");
        foreach (GameObject trophy in trophyObjects)
        {
            trophyTransforms.Add(trophy.transform);
            trophyStartPositions.Add(trophy.transform.position);
        }
    }

    void Update()
    {
        AnimateBee();
        AnimateSlimes();
        AnimateKeyBobbing();
        AnimateTrophyBobbing();
        RefreshNewTrophies();
    }

    void AnimateBee()
    {
        if (beeBlendShapeIndex == -1) return;

        beeWeight += (beeIncreasing ? 1 : -1) * beeSpeed * Time.deltaTime;
        beeWeight = Mathf.Clamp(beeWeight, 0f, 100f);
        if (beeWeight >= 100f || beeWeight <= 0f)
            beeIncreasing = !beeIncreasing;

        beeRenderer.SetBlendShapeWeight(beeBlendShapeIndex, beeWeight);
    }

    void AnimateSlimes()
    {
        if (slimeBlendShapeIndex1 == -1 || slimeBlendShapeIndex2 == -1) return;

        slimeWeight += (slimeIncreasing ? 1 : -1) * slimeSpeed * Time.deltaTime;
        slimeWeight = Mathf.Clamp(slimeWeight, 0f, 100f);
        if (slimeWeight >= 100f || slimeWeight <= 0f)
            slimeIncreasing = !slimeIncreasing;

        foreach (var renderer in slimeRenderers)
        {
            if (renderer == null) continue;
            renderer.SetBlendShapeWeight(slimeBlendShapeIndex1, slimeWeight);
            renderer.SetBlendShapeWeight(slimeBlendShapeIndex2, 100f - slimeWeight);
        }
    }

    void AnimateKeyBobbing()
    {
        if (keyTransforms == null || keyStartPositions == null) return;

        for (int i = 0; i < keyTransforms.Length; i++)
        {
            if (keyTransforms[i] == null) continue;

            float newY = keyStartPositions[i].y + Mathf.Sin(Time.time * bobSpeed + i) * bobHeight;
            Vector3 pos = keyTransforms[i].position;
            pos.y = newY;
            keyTransforms[i].position = pos;

            keyTransforms[i].Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        }
    }

    void AnimateTrophyBobbing()
    {
        for (int i = 0; i < trophyTransforms.Count; i++)
        {
            if (trophyTransforms[i] == null) continue;

            float newY = trophyStartPositions[i].y + Mathf.Sin(Time.time * trophyBobSpeed + i) * trophyBobHeight;
            Vector3 pos = trophyTransforms[i].position;
            pos.y = newY;
            trophyTransforms[i].position = pos;

            trophyTransforms[i].Rotate(Vector3.up, trophyRotateSpeed * Time.deltaTime, Space.World);
        }
    }

    void RefreshNewTrophies()
    {
        GameObject[] currentTrophies = GameObject.FindGameObjectsWithTag("Trophy");

        foreach (GameObject trophy in currentTrophies)
        {
            Transform t = trophy.transform;
            if (!trophyTransforms.Contains(t))
            {
                trophyTransforms.Add(t);
                trophyStartPositions.Add(t.position);
            }
        }
    }
}
