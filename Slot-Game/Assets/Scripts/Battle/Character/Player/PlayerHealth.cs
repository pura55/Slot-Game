using System;
using UnityEngine;

/// <summary>
/// プレイヤーヘルス
/// 
/// プレイヤーの体力を管理します
/// </summary>
public class PlayerHealth : MonoBehaviour, IDamageable, IHealable
{
    #region Config
    [Header("PlayerComponents")]
    [SerializeField] private PlayerManager playerManager; // プレイヤー管理者
    [SerializeField] private CharacterAnimation playerAnimation; // プレイヤーのアニメーション
    [SerializeField] private PlayerStatus playerStatus; // プレイヤーのステータス
    [SerializeField] private Knockback knockback; // ノックバック

    [Header("VFX")]
    [SerializeField] private GameObject healVFX; // スポーンエフェクト
    [SerializeField] private Vector3 vfxPosition = new Vector3(0, -1, 0); // エフェクトの座標
    #endregion

    #region State
    private int currentHitPoint = 10; // 現在の体力

    public event Action<Vector3, int, DamagedTarget> OnDamaged; // ダメージ表示用イベント

    public event Action<Vector3, int> OnHealed; // 回復テキスト表示用イベント
    #endregion

    /// @brief ダメージ処理を行います
    public void Damaged(int amount)
    {
        // ダメージ反映
        currentHitPoint -= amount;

        // ダメージ演出
        playerAnimation.SetDamagedPresentation();
        playerStatus.Event.EventShowDamage(transform.position, amount, DamagedTarget.PLAYER);
        OnDamaged?.Invoke(transform.position, amount, DamagedTarget.PLAYER);
        knockback.StartKnockback();

        Debug.Log("ダメージ(プレイヤー）：" + amount);

        // 0未満にならないよう固定
        if(currentHitPoint < 0)
        {
            currentHitPoint = 0;
        }

        if (currentHitPoint == 0)
        {
            Debug.Log("体力がありません");
            playerManager.SetState(CharacterStateInput.DEAD);
        }
    }

    /// @brief 回復処理を行います
    public void Healed(int amount)
    { 
        currentHitPoint += amount;
        if(playerStatus.PlayerHp <= currentHitPoint)
        {
            currentHitPoint = playerStatus.PlayerHp;
        }

        GenerateHealVFX();
        playerStatus.Event.EventShowHeal(transform.position, amount);
        OnHealed?.Invoke(transform.position, amount);
    }

    /// @brief 体力をリセットします
    public void ResetHealth()
    {
        currentHitPoint = playerStatus.PlayerHp;
    }

    /// @brief 回復エフェクトを生成します
    private void GenerateHealVFX()
    {
        Instantiate(healVFX, transform.position + vfxPosition, healVFX.transform.rotation);
    }
}
