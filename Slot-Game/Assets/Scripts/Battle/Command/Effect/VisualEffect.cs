using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

/// <summary>
/// バーチャルエフェクトを発生させるコマンド
/// </summary>
[CreateAssetMenu(menuName = "Command/Effect/VisualEffect_Create")]
public class VisualEffect : CommandEffect
{
    #region Config
    [SerializeField] private GameObject generateVisualEffect; // エフェクト

    //[SerializeField] private float effectDelay = 0.1f; // エフェクト発生の遅延
    #endregion

    public override void ApplyEffect(GameObject user, List<GameObject> targets)
    {
        foreach (GameObject target in targets)
        {
            if (target == null)
            {
                continue;
            }

            Vector3 targetPosition = target.transform.position;

            Instantiate(generateVisualEffect, targetPosition, Quaternion.identity);
            //EffectDelayAsync(targetPosition, Application.exitCancellationToken);
        }
    }

    ///// @brief エフェクト発生の遅延を待機します
    //private async void EffectDelayAsync(Vector3 position,CancellationToken token)
    //{
    //    await Awaitable.WaitForSecondsAsync(effectDelay, token);

    //    Instantiate(generateVisualEffect, position, Quaternion.identity);
    //}
}
