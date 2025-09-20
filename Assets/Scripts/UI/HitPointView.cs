using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HitPointView : MonoBehaviour
{
    [SerializeField] private Image hpView;

    public void UpdateProgress(float progress)
    {
        hpView.fillAmount = progress / 100 ;
    }
}
