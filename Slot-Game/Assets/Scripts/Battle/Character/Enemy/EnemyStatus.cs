using UnityEngine;
using System;

/// <summary>
/// エネミーステータス
/// 
/// 敵のステータスを保持します
/// </summary>
public class EnemyStatus : MonoBehaviour ,IBattleParticipant
{
    // ==========================================
    // 基本ステータス
    // ==========================================

    #region Config
    [Header("ID")]
    [SerializeField] private int enemyId = 1; // ID

    [Header("Components")]
    [SerializeField] private SimpleEnemyAI simpleEnemyAI; // 敵AI
    [SerializeField] private EnemyHealth enemyHealth; // 敵の体力
    [SerializeField] private Enemy_DataAccessor dataAccessor; // データアクセサー
    #endregion

    #region State
    // 体力
    public int EnemyHp { get { return enemyHp; } }
    private int enemyHp = 50;

    // 経験値
    public int EnemyExp { get { return experiencePoints; } }
    private int experiencePoints = 60;


    public int EnemyAtk { get { return attackPoints; } }
    private int attackPoints = 10;

    // 攻撃力の最小値
    public int EnemyAtKMin { get { return attackMinimumPoints; } }
    private int attackMinimumPoints = 0;

    // 攻撃力の最大値
    public int EnemyAtKMax { get { return attackMaximumPoints; } }
    private int attackMaximumPoints = 0;

    // 敵の名前
    public string EnemyName { get { return enemyName; } }
    private string enemyName = null;
    #endregion

    #region Method

    private void Awake()
    {
        if (dataAccessor.TryGetEnemy(enemyId, out enemyHp, out experiencePoints, out attackMinimumPoints, out attackMaximumPoints, out enemyName))
        {
            Debug.Log("敵データの取得成功");
        }
        RegisterForBattle();
    }

    private void Start()
    {
        enemyHealth.ResetHealth();
    }

    #endregion

    // ==========================================
    // バトル用ステータス
    // ==========================================

    #region Config
    [SerializeField] private BattleParticipantManager battleParticipantManager; // バトル登録管理者
    [SerializeField] private BattleEvent battleEvent; // バトルイベント
    #endregion

    #region State

    public IBattleable Battleable { get { return simpleEnemyAI; } } // バトル

    public IDamageable Damageable { get { return enemyHealth; } } // ダメージ

    public Vector3 Position { get { return transform.position; } } // 座標

    public BattleEvent Event { get { return battleEvent; } } // イベント

    public event Action OnActionFinished; // 行動終了イベント
    #endregion

    #region Method

    /// @brief 特定の処理を実行したいときにクラスの参照を取得します
    public bool TryGet<T>(out T ability) where T : class => TryGetComponent(out ability);

    /// @brief バトルへ登録します
    public void RegisterForBattle()
    {
        battleParticipantManager.RegisterEnemy(this);
    }

    /// @brief バトルから登録を解除します
    public void UnregisterForBattle()
    {
        battleParticipantManager.UnregisterEnemy(this);
    }

    /// @brief 準備を行います
    public void Ready()
    {

    }

    /// @brief バトルを開始します
    public void StartBattle()
    {
        simpleEnemyAI.SetState(CharacterStateInput.BATTLE);
    }

    /// @brief バトルから離脱します
    public void LeaveBattle()
    {
        UnregisterForBattle();
        simpleEnemyAI.ExecuteDead(true);
    }

    /// @brief 行動を終了を伝えます
    public void ActionFinished()
    {
        OnActionFinished?.Invoke();
    }
    #endregion
}