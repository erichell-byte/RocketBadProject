using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsScreen : MonoBehaviour
{
    [SerializeField] private Button backButton;
    [SerializeField] private GameObject menu;
    [SerializeField] private Button changeCameraMode;
    [SerializeField] private Button switchSound;

    public Action OnCameraChanged;
    public Action OnSoundSwitch;
    
    private void OnEnable()
    {
        backButton.onClick.AddListener(BackToMenu);
        changeCameraMode.onClick.AddListener(ChangeProjection);
        switchSound.onClick.AddListener(SwitchSound);
    }

    private void OnDisable()
    {
        backButton.onClick.RemoveListener(BackToMenu);
        changeCameraMode.onClick.RemoveListener(ChangeProjection);
        switchSound.onClick.RemoveListener(SwitchSound);
    }

    private void BackToMenu()
    {
        menu.SetActive(true);
        this.gameObject.SetActive(false);
    }
    
    private void ChangeProjection()
    {
        OnCameraChanged?.Invoke();
    }

    private void SwitchSound()
    {
        OnSoundSwitch?.Invoke();
    }
}
