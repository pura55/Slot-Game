using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// プールテキスト
/// 
/// プールされるテキストの基底クラス
/// </summary>
public abstract class PooledText : APooledObject
{
    #region Config
    [SerializeField] protected float lifeTime = 1f; // ライフタイム
    [SerializeField] protected TMP_Text textMeshPro; // ダメージのテキスト
    [SerializeField] protected RectTransform rectTransform; // トランスフォーム
    [SerializeField] protected float targetAt = 0.1f; // 目標への時間
    [SerializeField] protected Vector3 distanceOffset = new Vector3(0f, 1.5f, 0f);
    #endregion


    #region State
    protected Vector3 startPosition = Vector3.zero; // 開始座標
    #endregion

    /// @brief リリースを待機する関数
    protected IEnumerator WaitToRelease()
    {
        // リリース待機
        yield return new WaitForSeconds(lifeTime);

        Release();
    }

    /// @brief 移動処理を行います
    protected abstract IEnumerator Move();
}
