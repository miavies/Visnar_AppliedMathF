using UnityEngine;
using TMPro;

public class ChestDistanceSensor : MonoBehaviour
{
    public float detectionRadius = 10f;
    public TextMeshProUGUI distanceText;  

    private Transform nearestChest;

    void Update()
    {
        FindNearestChest();

        if (nearestChest != null)
        {
            Vector3 diff = nearestChest.position - transform.position;
            distanceText.text = $"Nearest Chest:\nX: {diff.x:F2} Y: {diff.y:F2} Z: {diff.z:F2}";
        }
        else
        {
            distanceText.text = "No chest nearby.";
        }
    }

    void FindNearestChest()
    {
        GameObject[] chests = GameObject.FindGameObjectsWithTag("Chest");
        float closestDistance = Mathf.Infinity;
        Transform closest = null;

        foreach (GameObject chest in chests)
        {
            float dist = Vector3.Distance(transform.position, chest.transform.position);
            if (dist < detectionRadius && dist < closestDistance)
            {
                closestDistance = dist;
                closest = chest.transform;
            }
        }

        nearestChest = closest;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
