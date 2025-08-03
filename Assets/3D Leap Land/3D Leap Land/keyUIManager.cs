using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class keyUIManager : MonoBehaviour
{
    public GameObject keyIconTemplate;
    public Transform iconPanel;

    private List<GameObject> keyIcons = new List<GameObject>();

    public void AddKeyIcon()
    {
        GameObject newIcon = Instantiate(keyIconTemplate, iconPanel);
        newIcon.SetActive(true);
        keyIcons.Add(newIcon);
    }

    public void RemoveKeyIcon()
    {
        if (keyIcons.Count > 0)
        {
            GameObject lastIcon = keyIcons[keyIcons.Count - 1];
            keyIcons.RemoveAt(keyIcons.Count - 1);
            Destroy(lastIcon);
        }
    }

    public void ResetKeys()
    {
        foreach (var icon in keyIcons)
        {
            Destroy(icon);
        }
        keyIcons.Clear();
    }
}
