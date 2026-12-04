using UnityEngine;

/// <summary>
/// バトルステートマシーン
/// 
/// バトルのステート全体を管理します
/// </summary>
public class BattleStateMachine : MonoBehaviour
{
    private IBattleState currentState;

    /// @biref ステートの変更を行います
    public void ChangeState(IBattleState nextState)
    {
        currentState?.Exit();

        currentState = nextState;

        currentState?.Enter();
    }

    /// @brief 状態処理を行います
    public void TickState()
    {
        currentState?.Tick();
    }
}
