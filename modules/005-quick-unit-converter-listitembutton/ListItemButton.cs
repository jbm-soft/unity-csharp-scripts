// Assets/Scripts/ListItemButton.cs
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ListItemButton : MonoBehaviour
{
    public TMP_Text title;
    public Button mainButton;
    public Button deleteButton;

    public void Setup(string text, System.Action onClick, System.Action onDelete)
    {
        if (title) title.text = text;

        if (mainButton)
        {
            mainButton.onClick.RemoveAllListeners();
            if (onClick != null) mainButton.onClick.AddListener(() => onClick());
        }

        if (deleteButton)
        {
            deleteButton.gameObject.SetActive(onDelete != null);
            deleteButton.onClick.RemoveAllListeners();
            if (onDelete != null) deleteButton.onClick.AddListener(() => onDelete());
        }
    }
}
