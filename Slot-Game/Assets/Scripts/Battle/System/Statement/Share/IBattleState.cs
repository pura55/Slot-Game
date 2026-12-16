
/// <summary>
/// バトルの状態インタフェース
/// </summary>
public interface IBattleState
{
    /// @brief 状態突入を行います
    void Enter();

    /// @brief 状態処理を行います
    BattleStateBase Tick();

    /// @brief 状態離脱を行います
    void Exit();
}
