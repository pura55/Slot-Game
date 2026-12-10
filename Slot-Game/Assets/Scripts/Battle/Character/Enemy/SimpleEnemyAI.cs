using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// シンプルエネミーAI
/// 
/// 敵のAI処理を行います
/// </summary>
public class SimpleEnemyAI : MonoBehaviour, IBattleable, IAmEnemy
{
    #region Config
    [Header("SettingValues")]
    [SerializeField] private int waitingTurn = 3; // 待機ターン
    [SerializeField] private bool isBoss = false; // ボスかどうかのフラグ

    [Header("EnemyComponents")]
    [SerializeField] private EnemyCommander enemyCommander; // 敵のコマンド指示
    [SerializeField] private EnemyMovement enemyMovement; // 敵の移動
    [SerializeField] private EnemyStatus enemyStatus; //敵のステータス

    [Header("OtherComponents")]
    [SerializeField] private LeftTurnManager leftTurnManager; // 待機ターン管理
    #endregion

    #region State
    public GameObject GameObject { get { return gameObject; } } // このオブジェクトの取得用ゲッター
    public List<IBattleable> EffectTargets { get; set; } // 行動によって効果を受ける対象

    public event Action<IBattleable> OnDead; // 死亡イベント
    public event Action<IBattleable> OnAct; // 行動時のイベント
    public event Action OnMove; // 移動のイベント
    public event Action OnStop; // 移動停止イベント

    private EnemyState enemyState = EnemyState.SPAWN; // 敵の状態

    private int currentWaitTurn; // 現在の待機ターン
    private const int activeTurn = 0; // 行動するターン

    private const float resetTime = 0.5f; // リセット時間

    public bool IsBoss { get {return isBoss; } } // ボスかどうかのフラグ
    #endregion
    void Start()
    {
        EffectTargets = new List<IBattleable>();
        SetState(CharacterStateInput.MOVE);
    }

    /// @brief 状態設定を行います
    public void SetState(CharacterStateInput input)
    {
        enemyState = (enemyState, input) switch
        {
            (EnemyState.SPAWN, CharacterStateInput.MOVE) => EnemyState.MOVE,
            (EnemyState.MOVE, CharacterStateInput.BATTLE) => EnemyState.BATTLE,
            (EnemyState.BATTLE, CharacterStateInput.DEAD) => EnemyState.DEAD,
            _ => enemyState
        };

        OnEnterState(enemyState);
    }

    /// @brief 各状態に入った際の処理を行います
    private void OnEnterState(EnemyState state)
    {
        switch (state)
        {
            case EnemyState.MOVE:
                enemyMovement.OperateMovement();
                OnMove?.Invoke();
                break;
            case EnemyState.BATTLE:
                OnStop.Invoke();
                currentWaitTurn = waitingTurn;
                leftTurnManager.OnText();
                leftTurnManager.ChangeLeftTurn(currentWaitTurn);
                break;
            case EnemyState.DEAD:
                ExecuteDead(true);
                break;
        }
    }

    /// @brief 行動実行処理を行います
    public void ExecuteAction()
    {
        OnAct?.Invoke(this);
    }

    /// @brief ターン減少処理を行います
    public void ReduceTurn(int turn)
    {
        if (currentWaitTurn == activeTurn)
        {
            return;
        }

        currentWaitTurn -= turn;
        leftTurnManager.ChangeLeftTurn(currentWaitTurn);

        if (currentWaitTurn == activeTurn)
        {
            StartCoroutine(WaitAction());
        }
    }

    // @brief 行動待機を行います
    IEnumerator WaitAction()
    {
        // 行動可能な状態になるまで待機します
        yield return new WaitUntil(() => BattleStateObserver.PlayerBattleState == CharacterBattleState.IDLE && BattleStateObserver.EnemyBattleState == CharacterBattleState.IDLE);

        Debug.Log("条件が満たされました！処理を再開します。");

        BattleStateObserver.EnemyBattleState = CharacterBattleState.ACTION;

        enemyCommander.OperateCommand(EnemyCommandType.LIGHT_ATTACK);
        currentWaitTurn = waitingTurn;
        leftTurnManager.ChangeLeftTurn(currentWaitTurn);
    }

    /// @brief 死亡時の処理を実行します
    /// @param isDefeated 討伐されたかどうかのフラグ
    private void ExecuteDead(bool isDefeated)
    {
        Debug.Log("敵が死亡します");
        OnDead?.Invoke(this);

        // プレイヤーに倒された場合のみ経験値処理を行うため
        // フラグによる判定を行います
        if(isDefeated)
        {
            PlayerLevelManager.GainExp(enemyStatus.EnemyExp);
        }

        Destroy(gameObject);
    }

    public void ObjectReset()
    {
        StartCoroutine(WaitReset());
    }

    /// @brief リセットタイム
    private IEnumerator WaitReset()
    {
        yield return new WaitForSeconds(resetTime);

        ExecuteDead(false);
    }
}
