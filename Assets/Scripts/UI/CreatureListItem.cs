using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CreatureListItem : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text nameText;

    public void Setup(
        CreatureData creature,
        bool photographed,
        Action<CreatureData> onSelected)
    {
        nameText.text = photographed ? creature.creatureName : "???";

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onSelected(creature));
    }
}
