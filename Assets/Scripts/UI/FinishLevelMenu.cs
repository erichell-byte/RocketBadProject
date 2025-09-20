using System;
using UnityEngine;
using UnityEngine.UI;

public class FinishLevelMenu : MonoBehaviour
{

    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button toMenuButton;

    public Action OnNextLevelButtonTouched;
    public Action OnMenuButtonTouched;

    private void Awake()
    {
        nextLevelButton.onClick.AddListener(NextButtonTouched);
        toMenuButton.onClick.AddListener(MenuButtonTouched);
    }

    private void OnDestroy()
    {
        nextLevelButton.onClick.RemoveListener(NextButtonTouched);
        toMenuButton.onClick.RemoveListener(MenuButtonTouched);
    }

    private void NextButtonTouched()
    {
        OnNextLevelButtonTouched?.Invoke();
    }

    private void MenuButtonTouched()
    {
        OnMenuButtonTouched?.Invoke();
    }
}
