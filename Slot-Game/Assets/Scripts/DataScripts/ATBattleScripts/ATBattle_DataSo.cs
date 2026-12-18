using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/ATBattle_Scriptable")]

/// <summary>
/// class explanation
/// </summary>
public class ATBattle_DataSo : ScriptableObject
{
    // member values
    #region State
    public List<ATBattle_DataBase> ATLottery;
    #endregion

    #region Public Methods
    public void CopyData(ATBattle_Data data)
    {
        ATLottery = new List<ATBattle_DataBase>();

        Debug.Log($"ÉRÉsÅ[Ç‹Ç≈ÇÕóàÇƒÇ‹Ç∑");

        foreach(var atlttery in data.ATLottery)
        {
            ATBattle_DataBase progressatlottery = new ATBattle_DataBase();
            progressatlottery.weight = atlttery.weight;
            progressatlottery.dragonName = atlttery.dragonName;

            ATLottery.Add(progressatlottery);
        }
    }
    #endregion
}
