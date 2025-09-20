using System;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private Button continueButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button menuButton;


    public Action ContinueButtonPressed;
    public Action SettingsButtonPressed;
    public Action MenuButtonPressed;

    private void OnEnable()
    {
        continueButton.onClick.AddListener(InvokeContinueAction);
        settingsButton.onClick.AddListener(InvokeSettingsAction);
        menuButton.onClick.AddListener(InvokeMenuAction);
    }
    
    private void OnDisable()
    {
        continueButton.onClick.RemoveListener(InvokeContinueAction);
        settingsButton.onClick.RemoveListener(InvokeSettingsAction);
        menuButton.onClick.RemoveListener(InvokeMenuAction);
    }

    private void InvokeMenuAction()
    {
        MenuButtonPressed?.Invoke();
    }

    private void InvokeSettingsAction()
    {
        SettingsButtonPressed?.Invoke();
    }

    private void InvokeContinueAction()
    {
        ContinueButtonPressed?.Invoke();    
    }
}
