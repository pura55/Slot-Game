using UnityEngine;
using System.Collections;

/// <summary>
/// ダメージテキスト
/// 
/// ダメージテキストの処理を行います
/// </summary>
public class DamageText : PooledText
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }


    /// @brief 情報を設定する関数
    public void SetInfo(Vector3 position, int damageAmount, DamagedTarget target)
    {
        // テキストを設定
        switch (target)
        {
            case DamagedTarget.ENEMY:
                textMeshPro.color = Color.white;
                textMeshPro.SetText("{0}", damageAmount);
                break;
            case DamagedTarget.PLAYER:
                textMeshPro.color = Color.red;
                textMeshPro.SetText("-{0}", damageAmount);
                break;
        }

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
