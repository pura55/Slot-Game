using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// プレイヤーマネージャー
/// 
/// プレイヤーの基本動作を管理します
/// </summary>
public class PlayerManager : MonoBehaviour, IBattleable
{
    #region Config
    [Header("PlayerComponents")]
    [SerializeField] private PlayerHealth playerHealth; // プレイヤーの体力
    [SerializeField] private PlayerAnimation playerAnimation; // プレイヤーのアニメーション
    [SerializeField] private PlayerCommander playerCommander; // プレイヤーコマンダー

    [Header("VFX")]
    [SerializeField] private GameObject spawnVFX; // スポーンエフェクト
    [SerializeField] private Vector3 spawnVfxPosition = new Vector3 (0, 0, 0);
    [SerializeField] private GameObject levelUpVFX; // レベルアップエフェクト

    [Header("SpawnTime")]
    [SerializeField] private float spawnPresentationTime = 2f; // スポーンの演出時間

    [Header("Mode")]
    [SerializeField] private BattleMode battleMode; // バトルモード
    #endregion

    #region State

    public event Action<IBattleable> OnDead; // 死亡時のイベント

    // プレイヤー状態
    private PlayerState playerState = PlayerState.SPAWN;

    // ステージの移動（ステージの移動であるが実質的なプレイヤーの移動）
    private StageMovement stageMovement;
    private bool isDead = false;
    #endregion

    #region Property
    public List<IBattleable> EffectTargets { get; set; } // 行動によって効果を受ける対象

    public PlayerState State { get { return playerState; } private set { playerState = value; } }

    public StageMovement Movement { set { stageMovement = value; } }

    public bool IsDead { get { return isDead; } } // 死亡フラグ
    #endregion

    private void OnEnable()
    {
        /// @ToDo ここにコマンドを使用する型を記入してイベントを追加してください
        /// @user ClassType.Function += OperateCommand;
        /// </例> SlotReel.OnCommand += OperateCommand;

        // イベントの登録
        Reelcontroller.OnSpin += InputMovement;

        StopButton.OnHit += InputCommand;

        PlayerLevelManager.OnLevelUp += GenerateLevelUpVFX;
    }

    private void OnDisable()
    {
        /// @ToDo ここにコマンドを使用する型を記入してイベントを削除してください
        /// @user ClassType.Function -= OperateCommand;
        /// </例> SlotReel.OnCommand -= OperateCommand;

        // イベントの解除
        Reelcontroller.OnSpin -= InputMovement;

        StopButton.OnHit -= InputCommand;

        PlayerLevelManager.OnLevelUp -= GenerateLevelUpVFX;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EffectTargets = new List<IBattleable>();
        StartCoroutine(WaitSpawnPresentation());
    }

    // Update is called once per frame
    void Update()
    {
    }

    /// @brief 入力処理を行います
    private void InputMovement()
    {
        if (playerState != PlayerState.IDLE || battleMode != BattleMode.NORMAL)
        {
            return;
        }

        SetState(CharacterStateInput.MOVE);
    }

    /// @brief コマンド入力処理を行います
    public void InputCommand(PlayerCommandType commandType)
    {
        // バトル時以外の入力は受け付けないため処理を抜けます
        if(playerState != PlayerState.BATTLE)
        {
            return;
        }

        playerCommander.OperateCommand(commandType);
    }

    /// @brief 状態設定を行います
    public void SetState(CharacterStateInput input)
    {
        playerState = (playerState, input) switch
        {
            (PlayerState.SPAWN, CharacterStateInput.IDLE) => PlayerState.IDLE,
            (PlayerState.IDLE, CharacterStateInput.MOVE) => PlayerState.MOVE,
            (PlayerState.IDLE, CharacterStateInput.READY) => PlayerState.READY,
            (PlayerState.MOVE, CharacterStateInput.READY) => PlayerState.READY,
            (PlayerState.READY, CharacterStateInput.BATTLE) => PlayerState.BATTLE,
            (PlayerState.BATTLE, CharacterStateInput.LEAVE) => PlayerState.IDLE,
            (PlayerState.BATTLE, CharacterStateInput.DEAD) => PlayerState.DEAD,
            (PlayerState.DEAD, CharacterStateInput.SPAWN) => PlayerState.SPAWN,
            _ => playerState
        };

        OnEnterState(playerState);
    }

    /// @brief 各状態に入った際の処理を行います
    private void OnEnterState(PlayerState state)
    {
        switch (state)
        {
            case PlayerState.SPAWN:
                break;
            case PlayerState.IDLE:
                playerAnimation.ChangeClip(MotionClipName.IDLE);
                break;
            case PlayerState.MOVE:
                playerAnimation.ChangeClip(MotionClipName.MOVE);
                break;
            case PlayerState.READY:
                playerAnimation.ChangeClip(MotionClipName.IDLE);
                break;
            case PlayerState.BATTLE:
                playerAnimation.ChangeClip(MotionClipName.IDLE);
                break;
            case PlayerState.DEAD:
                ExecuteDead();
                break;
        }

        stageMovement?.SetSpeed(state);
    }

    /// @brief 死亡時の処理を実行します
    private void ExecuteDead()
    {
        isDead = true;
        OnDead?.Invoke(this);
        playerAnimation.ChangeClip(MotionClipName.DEAD);
    }

    /// @brief プレイヤーのロールバックを行います
    public void ObjectReset()
    {
        isDead = false;
        playerHealth.ResetHealth();
        SetState(CharacterStateInput.SPAWN);
        stageMovement?.SetSpeed(playerState);
        StartCoroutine(WaitSpawnPresentation());
    }

    /// @brief スポーン演出の待機処理を行います
    IEnumerator WaitSpawnPresentation()
    {
        if (battleMode == BattleMode.NORMAL)
        {
            GenerateSpawnVFX();
        }

        yield return new WaitForSeconds(spawnPresentationTime);

        playerAnimation.SetSpawnPresentation();

        SetState(CharacterStateInput.IDLE);
    }

    /// @brief スポーンエフェクトを生成します
    private void GenerateSpawnVFX()
    {
        Instantiate(spawnVFX, transform.position + spawnVfxPosition, spawnVFX.transform.rotation, stageMovement.StageTransform);
    }
    
    private void GenerateLevelUpVFX()
    {
        Instantiate(levelUpVFX, transform.position + levelUpVFX.transform.position, levelUpVFX.transform.rotation, transform);
    }
}
