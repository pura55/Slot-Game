using System;
using System.Buffers;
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
    [SerializeField] private float attackDelay = 1f; // 攻撃遅延

    [Header("EnemyComponents")]
    [SerializeField] private EnemyCommander enemyCommander; // 敵のコマンド指示
    [SerializeField] private EnemyMovement enemyMovement; // 敵の移動
    [SerializeField] private EnemyStatus enemyStatus; //敵のステータス
    [SerializeField] private Knockback knockback; // ノックバック

    [Header("UI(ATバトルに出現する敵は設定しなくても問題ないです)")]
    [SerializeField] private LeftTurnManager leftTurnManager; // 待機ターン管理

    [Header("Mode")]
    [SerializeField] private BattleMode battleMode; // バトルモード

    [Header("Tracker")]
    [SerializeField] private EnemyKillTracker enemyKillTracker; // キルトラッカー
    #endregion

    #region State
    public event Action OnMove; // 移動のイベント
    public event Action OnStop; // 移動停止イベント

    private EnemyState enemyState = EnemyState.SPAWN; // 敵の状態

    private int currentWaitTurn; // 現在の待機ターン
    private const int activeTurn = 0; // 行動するターン

    private const float resetTime = 0.5f; // リセット時間

    private bool canAction = false; // 行動可能フラグ
    private bool isDead = false;
    #endregion

    #region Property
    public List<IBattleable> EffectTargets { get; set; } // 行動によって効果を受ける対象
    public bool IsBoss { get { return isBoss; } } // ボスかどうかのフラグ

    public bool CanAction { get { return canAction; } } // 行動フラグ

    public bool IsDead { get { return isDead; } } // 死亡フラグ
    #endregion

    void Start()
    {
        EffectTargets = new List<IBattleable>();
        SetState(CharacterStateInput.MOVE);
        canAction = false;
    }

    /// @brief 状態設定を行います
    public void SetState(CharacterStateInput input)
    {
        enemyState = (enemyState, input) switch
        {
            (EnemyState.SPAWN, CharacterStateInput.MOVE) => EnemyState.MOVE,
            (EnemyState.MOVE, CharacterStateInput.READY) => EnemyState.READY,
            (EnemyState.MOVE, CharacterStateInput.BATTLE) => EnemyState.BATTLE,
            (EnemyState.READY, CharacterStateInput.BATTLE) => EnemyState.BATTLE,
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
            case EnemyState.READY:
                OnStop?.Invoke();
                break;
            case EnemyState.BATTLE:
                OnStop?.Invoke();
                currentWaitTurn = waitingTurn;
                leftTurnManager?.OnText();
                leftTurnManager?.ChangeLeftTurn(currentWaitTurn);
                break;
            case EnemyState.DEAD:
                isDead = true;
                break;
        }
    }

    /// @brief ターン減少処理を行います
    public void ReduceTurn(int turn)
    {
        if (currentWaitTurn == activeTurn)
        {
            return;
        }

        currentWaitTurn -= turn;
        leftTurnManager?.ChangeLeftTurn(currentWaitTurn);

        if (currentWaitTurn == activeTurn)
        {
            canAction = true;
        }
    }

    /// @brief 行動を実行します
    public void ExecuteAction()
    {
        if (!canAction  && battleMode == BattleMode.NORMAL)
        {
            return;
        }
        canAction = false;

        StartCoroutine(WaitAction());
    }

    // @brief 行動待機を行います
    IEnumerator WaitAction()
    {
        // 行動可能な状態になるまで待機します
        yield return new WaitForSeconds(attackDelay);

        enemyCommander.OperateCommand();
        currentWaitTurn = waitingTurn;
        leftTurnManager?.ChangeLeftTurn(currentWaitTurn);
    }

    /// @brief 死亡時の処理を実行します
    /// @param isDefeated 討伐されたかどうかのフラグ
    public void ExecuteDead(bool isDefeated)
    {
        Debug.Log("敵が死亡します");
        // プレイヤーに倒された場合のみ経験値処理を行うため
        // フラグによる判定を行います
        if(isDefeated)
        {
            PlayerLevelManager.GainExp(enemyStatus.EnemyExp);
            enemyKillTracker?.AddKill();
            StartCoroutine(WaitDead());
            return;
        }

        Destroy(gameObject);
    }

    public void ObjectReset()
    {
        StartCoroutine(WaitReset());
    }

    /// @brief 死亡を待機します
    private IEnumerator WaitDead()
    {
        yield return new WaitUntil(() => !knockback.IsMovement);
        Destroy(gameObject);
    }

    /// @brief リセット待機
    private IEnumerator WaitReset()
    {
        yield return new WaitForSeconds(resetTime);

        ExecuteDead(false);
    }
}
