using UnityEngine;
using System.Collections;

public class Chest : MonoBehaviour
{
    public int requiredKeys = 3;
    public SkinnedMeshRenderer skinnedMeshRenderer;
    public int blendShapeIndex = 0;
    public GameObject trophyPrefab;

    private bool isOpen = false;

    public void TryOpen()
    {
        if (isOpen) return;

        isOpen = true;
        StartCoroutine(AnimateOpen());
    }

    private IEnumerator AnimateOpen()
    {
        float weight = 0f;

        while (weight < 100f)
        {
            weight += Time.deltaTime * 100f;
            skinnedMeshRenderer.SetBlendShapeWeight(blendShapeIndex, weight);
            yield return null;
        }

        skinnedMeshRenderer.SetBlendShapeWeight(blendShapeIndex, 100f);
        Debug.Log("Chest fully opened!");

        yield return new WaitForSeconds(1f);

       
        if (trophyPrefab != null)
        {
            GameObject trophy = Instantiate(trophyPrefab, transform.position, Quaternion.identity);
            trophy.tag = "Trophy";
        }
        else
        {
            Debug.LogWarning("Trophy prefab not assigned!");
        }

        Destroy(gameObject);
    }

}
