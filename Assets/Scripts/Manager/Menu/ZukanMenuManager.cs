using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class ZukanMenuManager : MonoBehaviour
{
    [Header("データ")]
    [SerializeField] private CreatureData[] creatures;
    [SerializeField] private SaveManager saveManager;

    [Header("リスト")]
    [SerializeField] private Transform listContent;
    [SerializeField] private CreatureListItem listItemPrefab;

    [Header("詳細表示")]
    [SerializeField] private Image detailIcon;
    [SerializeField] private TMP_Text detailName;
    [SerializeField] private TMP_Text detailDescription;
    [SerializeField] private Sprite unknownIcon;

    private void Start()
    {
        CreateList();

        if (creatures.Length > 0)
        {
            ShowCreature(creatures[0]);
        }
    }

    private void CreateList()
    {
        foreach (CreatureData creature in creatures)
        {
            bool photographed = saveManager.HasPhotographed(creature.id);

            CreatureListItem item =
                Instantiate(listItemPrefab, listContent);

            item.Setup(creature, photographed, ShowCreature);
        }
    }

    private void ShowCreature(CreatureData creature)
    {
        bool photographed = saveManager.HasPhotographed(creature.id);

        if (photographed)
        {
            detailIcon.sprite = creature.icon;
            detailIcon.enabled = true;
            detailName.text = creature.creatureName;
            detailDescription.text = creature.description;
        }
        else
        {
            detailIcon.sprite = unknownIcon;
            detailIcon.enabled = unknownIcon != null;
            detailName.text = "???";
            detailDescription.text = "???";
        }
    }
}
