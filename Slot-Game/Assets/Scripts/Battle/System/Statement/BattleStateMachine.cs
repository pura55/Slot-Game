using UnityEngine;

/// <summary>
/// バトルステートマシーン
/// 
/// バトルのステート全体を管理します
/// </summary>
public class BattleStateMachine : MonoBehaviour
{
    public BattleStateBase CurrentState { get { return currentState; } }
    private BattleStateBase currentState;

    /// @brief ステートの変更を行います
    public void ChangeState(BattleStateBase nextState)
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
