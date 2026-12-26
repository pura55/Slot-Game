using UnityEngine;
using System.Collections;

/// <summary>
/// ヒールテキスト
/// 
/// 回復テキストの処理を行います
/// </summary>
public class HealText : PooledText
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    /// @brief 情報を設定する関数
    public void SetInfo(Vector3 position, int healAmount)
    {
        // テキストを設定
        textMeshPro.color = Color.green;
        textMeshPro.SetText("+{0}", healAmount);

        rectTransform.position = new Vector3(position.x, position.y, position.z);
        startPosition = position;
        StartCoroutine(Move());
    }

    /// @brief 移動処理を行います
    protected override IEnumerator Move()
    {
        // 移動処理の設定
        float knockPower = 0f;
        Vector3 target = startPosition + distanceOffset;

        // 後退処理
        for (float t = 0f; t < targetAt; t += Time.deltaTime)
        {
            float progressRate = t / targetAt;
            knockPower = 1f - (1f - progressRate) * (1f - progressRate);
            rectTransform.position = Vector3.Lerp(startPosition, target, knockPower);

            yield return null;
        }

        rectTransform.position = target;

        StartCoroutine(WaitToRelease());
    }
}
