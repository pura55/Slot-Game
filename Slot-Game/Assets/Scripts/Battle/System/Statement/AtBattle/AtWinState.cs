using UnityEngine;

/// <summary>
/// ウィンステート
/// 
/// 勝利状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/At_WinState_Create")]
public class AtWinState : WinState
{
    /// @brief 状態突入を行います
    public override void Enter()
    {
        isFinished = true;
    }

    /// @brief 状態離脱を行います
    public override void Exit()
    {
        Debug.Log("バトルを終了します");
    }
}
