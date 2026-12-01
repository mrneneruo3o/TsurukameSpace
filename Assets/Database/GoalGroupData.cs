using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Goal Group")]
public class GoalGroupData : ScriptableObject
{
    public string id;
    public string title;
    public List<GoalData> subGoals = new();
}