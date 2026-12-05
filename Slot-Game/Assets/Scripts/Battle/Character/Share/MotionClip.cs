using UnityEngine;

/// <summary>
/// モーションクリップ
/// 
/// 一つのアニメーションクリップです
/// </summary>
[CreateAssetMenu(menuName = "Battle/MotionClip_Create")]
public class MotionClip : ScriptableObject
{
    #region Config
    public Sprite[] clip; // クリップ
    #endregion
}
