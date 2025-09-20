using System;
using System.Collections.Generic;
using DefaultNamespace;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "GameData/new Data")]
public class GameData : ScriptableObject
{
    public bool gameOrientationIsPerspective;
    public int score;
    public int currentSkinIndex;
    public List<SkinData> skins;
    public bool soundIsOff;
}
