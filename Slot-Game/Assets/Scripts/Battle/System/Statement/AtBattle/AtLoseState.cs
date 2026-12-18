using UnityEngine;

/// <summary>
/// ATルーズテート
/// 
/// ATバトルの敗北状態を管理します
/// </summary>
[CreateAssetMenu(menuName = "BattleState/At_LoseState_Create")]
public class AtLoseState : LoseState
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
