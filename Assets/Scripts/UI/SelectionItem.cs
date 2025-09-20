using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectionItem : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private int id;

    public Action<int> OnItemSelected;
        
    public void OnPointerClick(PointerEventData eventData)
    {
        OnItemSelected?.Invoke(id);
    }
}
