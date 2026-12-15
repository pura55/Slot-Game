using UnityEngine;
using System;

/// <summary>
/// エネミーステータス
/// 
/// 敵のステータスを保持します
/// </summary>
public class PlayerStatus : MonoBehaviour ,IBattleParticipant
{
    // ==========================================
    // 基本ステータス
    // ==========================================

    #region Config
    [Header("Components")]
    [SerializeField] private Player_DataAccessor dataAccessor; // データアクセサー
    [SerializeField] private PlayerManager playerManager; // プレイヤーマネージャー
    [SerializeField] private PlayerHealth playerHealth; // プレイヤーヘルス

    [Header("DamageCommandEffect")]
    [SerializeField] private DamageEffect heavyDamage; // 強ダメージ
    [SerializeField] private DamageEffect lightDamage; // 弱ダメージ
    #endregion

    #region State
    // プレイヤーの体力（現状の体力ではなく最大値）
    public int PlayerHp { get { return playerHp; } }
    private int playerHp = 50; 

    private int heavyAttackDamage = 50; // ダメージ量（強）
    private int lightAttackDamage = 15; // ダメージ量（弱）
    #endregion

    #region Method

    private void OnEnable()
    {
        PlayerLevelManager.OnLevelUp += UpdateStatus;
    }

    private void OnDisable()
    {
        PlayerLevelManager.OnLevelUp -= UpdateStatus;
        UnregisterForBattle();
    }

    private void Start()
    {
        InitStatus();
        RegisterForBattle();
    }

    /// @brief ステータスの初期化を行います
    private void InitStatus()
    {
        UpdateStatus();
        playerHealth.ResetHealth();
    }

    /// @brief ステータスの更新を行います
    private void UpdateStatus()
    {
        dataAccessor.TryGetStatus(PlayerLevelManager.CurrentLevel, out playerHp, out lightAttackDamage, out heavyAttackDamage);
        UpdateDamageAmount();
    }

    /// @brief ダメージ量の更新を行います
    private void UpdateDamageAmount()
    {
        heavyDamage.DamageAmount = heavyAttackDamage;
        lightDamage.DamageAmount = lightAttackDamage;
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

    public IBattleable Battleable { get { return playerManager; } } // バトル

    public IDamageable Damageable { get { return playerHealth; } } // ダメージ

    public Vector3 Position { get { return transform.position; } } // 座標

    public BattleEvent Event {  get { return battleEvent; } }

    public event Action OnActionFinished; // 行動終了イベント
    #endregion

    #region Method

    /// @brief 特定の処理を実行したいときにクラスの参照を取得します
    public bool TryGet<T>(out T ability) where T : class => TryGetComponent(out ability);

    /// @brief バトルへ登録します
    public void RegisterForBattle()
    {
        battleParticipantManager.RegisterPlayer(this);
    }

    /// @brief バトルから登録を解除します
    public void UnregisterForBattle()
    {
        battleParticipantManager.UnregisterPlayer(this);
    }

    /// @brief 準備を行います
    public void Ready()
    {
        playerManager.SetState(CharacterStateInput.READY);
    }

    /// @brief バトルを開始します
    public void StartBattle()
    {
        playerManager.SetState(CharacterStateInput.BATTLE);
    }

    /// @brief バトルから離脱します
    public void LeaveBattle()
    {
        playerManager.SetState(CharacterStateInput.LEAVE);
    }

    /// @brief 行動を終了を伝えます
    public void ActionFinished()
    {
        OnActionFinished?.Invoke();
    }
    #endregion
}
