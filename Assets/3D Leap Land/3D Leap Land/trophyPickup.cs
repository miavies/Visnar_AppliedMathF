using UnityEngine;

public class trophyPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bee"))
        {

            if (trophyUIManager.instance != null)
            {
                trophyUIManager.instance.AddTrophyIcon();
            }

            
            Destroy(gameObject);
        }
    }
}
