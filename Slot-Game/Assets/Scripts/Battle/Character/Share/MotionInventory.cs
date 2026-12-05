using UnityEngine;

/// <summary>
/// モーションクリップネーム
/// 
/// モーションの名前
/// </summary>
public enum MotionClipName
{ 
    IDLE,
    MOVE,
    ATTACK,
    DEAD
}

/// <summary>
/// モーションインベントリー
/// 
/// モーションを管理します
/// </summary>
[CreateAssetMenu(menuName = "Battle/MotionInventory_Create")]
public class MotionInventory : ScriptableObject
{
    #region Config
    [Header("CLIPS")]
    [SerializeField] private MotionClip idleClip; // 待機クリップ
    [SerializeField] private MotionClip walkClip; // 移動クリップ
    [SerializeField] private MotionClip attackClip; // 攻撃クリップ
    [SerializeField] private MotionClip deadClip; // 死亡クリップ 
    #endregion

    /// @brief クリップの取得を行います
    public Sprite[] GetClip(MotionClipName motionClipName)
    {
        switch (motionClipName)
        {
            case MotionClipName.IDLE:
                return idleClip.clip;
            case MotionClipName.MOVE:
                return walkClip.clip;
            case MotionClipName.ATTACK:
                return attackClip.clip;
            case MotionClipName.DEAD:
                return deadClip.clip;
            default: return idleClip.clip;
        }
    }
}
