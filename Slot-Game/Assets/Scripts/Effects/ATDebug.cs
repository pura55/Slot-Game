using UnityEngine;
using UnityEngine.InputSystem;

public class ATDebug : MonoBehaviour
{
    [Header("AT演出管理")]
    [SerializeField] private ATEffectManager atEffectManager;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (atEffectManager == null)
            return;

        // AT演出開始
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            atEffectManager.PlayAT();

            Debug.Log("AT演出開始");
        }

        // AT演出終了
        if (Keyboard.current.yKey.wasPressedThisFrame)
        {
            atEffectManager.EndAT();

            Debug.Log("AT演出終了");
        }
    }
}