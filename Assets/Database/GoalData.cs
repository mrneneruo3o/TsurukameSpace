using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 目標のデータを管理する
/// </summary>
[CreateAssetMenu(menuName = "Game/Goal Data")]
public class GoalData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public Sprite detailImage;
    [TextArea]
    public string description;
}
