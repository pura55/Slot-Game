using System;
using UnityEngine;

/// <summary>
/// エネミーヘルス
/// 
/// 敵の体力を管理します
/// </summary>
public class EnemyHealth : MonoBehaviour, IDamageable
{
    #region Config
    [Header("EnemyComponents")]
    [SerializeField] private SimpleEnemyAI simpleEnemyAI; // 敵AI
    [SerializeField] private CharacterAnimation enemyAnimation; // 敵のアニメーション
    [SerializeField] private EnemyStatus enemyStatus;
    [SerializeField] private Knockback knockback; // ノックバック
    #endregion

    #region State
    private int currentHitPoint = 20; // 体力

    public event Action<Vector3, int, DamagedTarget> OnDamaged; // ダメージ表示用イベント
    #endregion

    /// @brief ダメージ処理を行います
    public void Damaged(int amount)
    {
        // 体力が既に0の場合処理を抜けます
        if(currentHitPoint == 0)
        {
            return;
        }

        currentHitPoint -= amount;

        enemyAnimation.SetDamagedPresentation();
        enemyStatus.Event.EventShowDamage(transform.position, amount, DamagedTarget.ENEMY);
        OnDamaged?.Invoke(transform.position, amount, DamagedTarget.ENEMY);
        knockback.StartKnockback();

        Debug.Log("ダメージ(敵）：" + amount);

        // 0未満にならないよう固定
        if (currentHitPoint < 0)
        {
            currentHitPoint =  0;
        }

        if(currentHitPoint == 0)
        {
            Debug.Log("体力がありません");
            simpleEnemyAI.SetState(CharacterStateInput.DEAD);
        }
    }

    /// @brief 体力をリセットします
    public void ResetHealth()
    {
        currentHitPoint = enemyStatus.EnemyHp;
    }
}
