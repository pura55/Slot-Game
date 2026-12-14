using UnityEngine;

/// <summary>
/// バトルステートマシーン
/// 
/// バトルのステート全体を管理します
/// </summary>
public class BattleStateMachine : MonoBehaviour
{
    #region　Config
    [SerializeField] private BattleStateBase initialState; //初期状態
    #endregion

    public BattleStateBase CurrentState { get; private set; } // 現在の状態

    /// @brief 初期化状態のステートを呼び出します
    private void Start() => ChangeState(initialState);

    private void Update()
    {
        if (CurrentState == null)
        {
            return;
        }

        // 遷移先の主導権をステートに持たせるため
        // Tickが条件を達成しない限り更新処理を続けます
        var next = CurrentState.Tick();

        if (next != null) 
        {
            ChangeState(next);
        }
    }

    /// @brief ステートの変更を行います
    private void ChangeState(BattleStateBase nextState)
    {
        CurrentState?.Exit();

        CurrentState = nextState;

        CurrentState?.Enter();
    }

    /// @brief ステートをリセットします
    public void ResetState()
    {
        ChangeState(initialState);
    }
}