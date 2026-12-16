using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

/// <summary>
/// ステージアニメーション
/// 
/// ステージのアニメーション処理を行います
/// </summary>
public class StageAnimation : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [Header("Clip")]
    [SerializeField] private MotionClip motionClip; // クリップ

    [Header("SETTINGS")]
    [SerializeField] private float secondPerSprite = 0.5f; // １スプライトの更新にかかる時間

    [SerializeField] private SpriteRenderer spriteRenderer; // スプライトレンダラー
    #endregion

    // member values
    #region State
    private int spriteIndex = 0; // スプライト番号
    private float spriteTimer = 0; // スプライトの経過時間
    private Sprite[] currentClip; // 現在のクリップ
    #endregion

    // (ex) get,set
    #region Properties
    #endregion

    // default method
    #region Unity Lifecycle
    private void Awake()
    {
        ResetAnimation();
    }
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods

    /// @brief アニメーションをリセットします
    protected void ResetAnimation()
    {
        if(currentClip != motionClip.clip)
        {
            currentClip = motionClip.clip;
        }

        // 自動停止用トークンを渡す
        var token = this.GetCancellationTokenOnDestroy();

        // ループ処理を起動
        UpdateSpriteLoopAsync(token).Forget();
    }

    /// @brief ループでスプライトを更新し続ける関数
    /// @param token オブジェクトが削除された際に関数を停止するためのトークン
    private async UniTaskVoid UpdateSpriteLoopAsync(CancellationToken token)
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
            spriteIndex = 0;
        }

        return currentClip[spriteIndex];
    }
    #endregion
}
