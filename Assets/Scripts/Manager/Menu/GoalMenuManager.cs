using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class GoalMenuManager : MonoBehaviour
{
    //セーブマネージャーを参照する
    [SerializeField] private SaveManager saveManager;
    //GoalGroupDataを参照する
    [SerializeField] private GoalGroupData goalGroup;
    //大目標を表示するテキスト
    [SerializeField] private TMP_Text mainGoalText;
    //小目標を表示するテキスト
    [SerializeField] private TMP_Text subGoalsText;

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {

        //ゴールグループの参照がないまたはセーブマネージャーの参照がないまたは表示するテキストがない
        if (goalGroup == null || saveManager == null ||
            mainGoalText == null || subGoalsText == null)
        {
            Debug.LogError("GoalMenuManager の参照が設定されていません。");
            return;
        }

        //stringで文字列を編集するよりStringBuilderを使うと便利らしい
        var text = new StringBuilder();
        //小目標が存在するかどうか
        bool allCompleted = goalGroup.subGoals.Count > 0;

        //小目標の一つ一つに対して以下の処理を行う
        foreach (GoalData goal in goalGroup.subGoals)
        {
            bool completed = saveManager.IsGoalCompleted(goal.id);

            if (!completed)
                allCompleted = false;

            text.AppendLine($"{(completed ? "★" : "□")} {goal.title}");
        }

        mainGoalText.text =
            $"{(allCompleted ? "★" : "□")} {goalGroup.title}";

        subGoalsText.text = text.ToString();

        Debug.Log(
            $"表示先={subGoalsText.name}, " +
            $"文字数={subGoalsText.text.Length}, " +
            $"高さ={subGoalsText.rectTransform.rect.height}"
        );
    }
}
