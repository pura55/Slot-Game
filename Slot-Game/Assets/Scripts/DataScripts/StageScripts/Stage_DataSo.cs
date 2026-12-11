using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// class explanation
/// </summary>

[CreateAssetMenu(menuName = "Data/Stage_Scriptable")]

public class Stage_DataSo : ScriptableObject
{

    // member values
    #region State
    public List<Stage_DataBase> Stage;
    #endregion


    #region Public Methods
    public void CopyData(Stage_Data data)
    {
        Stage = new List<Stage_DataBase>();

        Debug.Log($"コピーまでは来てます");

        foreach (var stage in data.Stage)
        {
            Debug.Log($"データコピー中");

            // 実体を作る
            Stage_DataBase progressStage = new Stage_DataBase();
            progressStage.wave = stage.wave;
            progressStage.ID = stage.ID;

            // 実体を入れる
            Stage.Add(progressStage);
        }
    }
    #endregion

}
