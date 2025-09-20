using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectLevelScreen : MonoBehaviour
{
    [SerializeField] private List<SelectionItem> levelsItem;
    [SerializeField] private Button backButton;
    [SerializeField] private GameObject menu;
    
    private void OnEnable()
    {
        foreach (var item in levelsItem)
        {
            item.OnItemSelected += LoadLevel;
        }
        backButton.onClick.AddListener(BackToMenu);
    }
    private void OnDisable()
    {
        foreach (var item in levelsItem)
        {
            item.OnItemSelected -= LoadLevel;
        }
    }
    
    private void BackToMenu()
    {
        menu.SetActive(true);
        this.gameObject.SetActive(false);
    }

    private void LoadLevel(int index)
    {
        SceneManager.LoadScene(index);
    }
    
    

    
    
    
}
