using UnityEngine;
using System.Collections.Generic;

public class trophyUIManager : MonoBehaviour
{
    public GameObject trophyIconTemplate;
    public Transform trophyIconPanel;
    public GameObject youWonTemplate; 

    private List<GameObject> trophyIcons = new List<GameObject>();
    private int trophyCount = 0;
    private const int trophiesToWin = 2;

    public static trophyUIManager instance;

    private void Awake()
    {
        if (instance == null) instance = this;

        if (youWonTemplate != null)
            youWonTemplate.SetActive(false); 
    }

    public void AddTrophyIcon()
    {
        Debug.Log("Trophy collected and icon added!");
        GameObject newIcon = Instantiate(trophyIconTemplate, trophyIconPanel);
        newIcon.SetActive(true);
        trophyIcons.Add(newIcon);

        trophyCount++;

        if (trophyCount >= trophiesToWin)
        {
            Debug.Log("You Won!");
            if (youWonTemplate != null)
                youWonTemplate.SetActive(true);
        }
    }

    public void RemoveTrophyIcon()
    {
        if (trophyIcons.Count > 0)
        {
            GameObject lastIcon = trophyIcons[trophyIcons.Count - 1];
            trophyIcons.RemoveAt(trophyIcons.Count - 1);
            Destroy(lastIcon);
            trophyCount--;
        }
    }

    public void ResetTrophies()
    {
        foreach (var icon in trophyIcons)
        {
            Destroy(icon);
        }
        trophyIcons.Clear();
        trophyCount = 0;

        if (youWonTemplate != null)
            youWonTemplate.SetActive(false);
    }
}
