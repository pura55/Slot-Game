using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// プレイヤーアニメーション
/// 
/// プレイヤーのアニメーション処理を行います
/// </summary>
public class PlayerAnimation : CharacterAnimation
{
    #region Config
    [SerializeField] private Color spawnColor = new Color(1f,1f, 1f, 0f); // スポーン時の色
    #endregion

    #region State
    // スポーン
    private float maxAlpha = 1f; // α値の最大値
    private float increaseSpawnAlpha = 1f; // スポーン時のα値の増加
    private bool isSpawn = false; // スポーンのフラグ
    #endregion


    private void OnEnable()
    {
        PlayerCommander.OnAttack += ChangeAttack;
    }

    private void OnDisable()
    {
        PlayerCommander.OnAttack -= ChangeAttack;
    }

    void Start()
    {
        ResetAnimation();

        spriteRenderer.color = spawnColor;
    }

    void Update()
    {
        if(isSpawn)
        {
            ExecuteSpawnPresentation();
        }

        if(isDamaged)
        {
            ExecuteDamagedPresentation();
        }
    }

    /// @brief スポーンの演出を設定します
    public void SetSpawnPresentation()
    {
        spriteRenderer.color = spawnColor;
        isSpawn = true;
    }

    /// @brief プレイヤーのα値を増加させます
    private void ExecuteSpawnPresentation()
    {
        Color alpha = spriteRenderer.color;
        alpha.a += increaseSpawnAlpha * Time.deltaTime;
        if(maxAlpha <= alpha.a)
        {
            alpha.a = maxAlpha;
            isSpawn = false;
        }
        spriteRenderer.color = alpha;
    }

    /// @brief 攻撃モーションに移行します
    private void ChangeAttack()
    {
        ChangeClip(MotionClipName.ATTACK);
    }
}
