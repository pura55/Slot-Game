using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

/// <summary>
/// キャラクターの基底アニメーションクラス
/// 
/// キャラクターの共通アニメーション処理を行います
/// </summary>
public abstract class CharacterAnimation : MonoBehaviour
{
    #region Config
    [Header("RENDERER")]
    [SerializeField] protected SpriteRenderer spriteRenderer; // スプライトレンダラー

    [Header("SETTINGS")]
    [SerializeField] protected float secondPerSprite = 0.5f; // １スプライトの更新にかかる時間
    [SerializeField] protected MotionInventory motionInventory; // モーションインベントリー

    [SerializeField] protected bool hasAnimationDead = false; // 死亡アニメーションを持っているかどうかのフラグ
    #endregion

    #region State
    protected int spriteIndex = 0; // スプライト番号
    protected float spriteTimer = 0; // スプライトの経過時間
    protected Sprite[] currentClip; // 現在のクリップ

    // ダメージ
    protected const float damagedRedColor = 1f; // ダメージ時の赤色
    protected const float damagedAlpha = 1f; // ダメージ時のα値
    protected float currentDamagedColor = 1f; // 現在のダメージの色
    protected float rateColorChange = 15f; // 色の変色速度
    protected bool isDamaged = false; // ダメージフラグ
    protected bool isCharacterRed = false; // キャラクターが赤くなったかどうかのフラグ
    #endregion

    /// @brief ループでスプライトを更新し続ける関数
    /// @param token オブジェクトが削除された際に関数を停止するためのトークン
    protected async UniTaskVoid UpdateSpriteLoopAsync(CancellationToken token)
    {
        // ループから抜けるためにトークンを監視
        while (!token.IsCancellationRequested)
        {
            // 時間分待機して、新しいスプライトを受け取る
            spriteRenderer.sprite = await WaitChangeTimeAsync(token);
        }
    }

    /// @brief スプライトの変更を待機する関数 
    /// @param token オブジェクトが削除された際に関数を停止するためのトークン
    protected async UniTask<Sprite> WaitChangeTimeAsync(CancellationToken token)
    {

        //// 時間分待機します
        //await UniTask.DelayFrame(TimeSpan.FromSeconds(secondPerSprite));

        spriteTimer = 0f;

        // 指定秒数経過まで、毎フレーム待機を繰り返す
        while (spriteTimer < secondPerSprite)
        {
            await UniTask.Yield(PlayerLoopTiming.Update, token);

            spriteTimer += Time.deltaTime;
        }

        spriteIndex++;
        if (currentClip.Length <= spriteIndex)
        {

            if(currentClip == motionInventory.GetClip(MotionClipName.ATTACK))
            {
                ChangeClip(MotionClipName.IDLE);
            }

            if(hasAnimationDead)
            {
                if (currentClip == motionInventory.GetClip(MotionClipName.DEAD))
                {
                    // 死亡状態のクリップでとどめるため減算
                    spriteIndex = currentClip.Length - 1;
                    return currentClip[spriteIndex];
                }
            }

            spriteIndex = 0;
        }

        return currentClip[spriteIndex];
    }

    /// @モーションクリップを変更します 
    public void ChangeClip(MotionClipName motionClipName)
    {
        if(currentClip == motionInventory.GetClip(MotionClipName.ATTACK) && spriteIndex < currentClip.Length - 1)
        {
            return;
        }

        spriteTimer = 0f;
        spriteIndex = 0;

        currentClip = motionInventory.GetClip(motionClipName);
    }

    /// @brief ダメージ演出を設定します
    public void SetDamagedPresentation()
    {
        isDamaged = true;
        isCharacterRed = false;
    }

    /// @brief ダメージ変出を実行します
    protected void ExecuteDamagedPresentation()
    {
        // ダメージ色
        Color damagedColor;

        // 赤色から通常色
        if (isCharacterRed)
        {
            currentDamagedColor += rateColorChange * Time.deltaTime;
            // 他の色が赤色と同等以上になったら変色を終了
            if (damagedRedColor <= currentDamagedColor)
            {
                currentDamagedColor = damagedRedColor;
                isDamaged = false;
            }
        }
        else // 通常色から赤色
        {
            currentDamagedColor -= rateColorChange * Time.deltaTime;

            // 色の最低値になった場合通常色への変化に切り替えます
            if (currentDamagedColor <= 0)
            {
                currentDamagedColor = 0;
                isCharacterRed = true;
            }
        }

        damagedColor = new Color(damagedRedColor, currentDamagedColor, currentDamagedColor, damagedAlpha);
        spriteRenderer.color = damagedColor;
    }

    /// @brief アニメーションをリセットします
    protected void ResetAnimation()
    {
        ChangeClip(MotionClipName.IDLE);

        // 自動停止用トークンを渡す
        var token = this.GetCancellationTokenOnDestroy();

        // ループ処理を起動
        UpdateSpriteLoopAsync(token).Forget();
    }

    /// @brief 待機モーションに遷移します
    protected void ChangeIdle()
    {
        ChangeClip(MotionClipName.IDLE);
    }

    /// @brief 攻撃モーションに移行します
    protected void ChangeAttack()
    {
        ChangeClip(MotionClipName.ATTACK);
    }

    /// @brief 移動モーションに遷移します
    protected void ChangeMove()
    {
        ChangeClip(MotionClipName.MOVE);
    }
}
