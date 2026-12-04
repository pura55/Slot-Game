using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 新バトルマネージャー
/// </summary>
public class NewBattleManager : MonoBehaviour
{
    #region Config
    [Header("State")]
    [SerializeField] private BattleStateMachine battleStateMachine; // ステートマシーン
    [SerializeField] private List<BattleStateBase> battleStates; // 各ステート
    #endregion

    private void Start()
    {

    }

　　private void StartBattle()
    {

    }
}
