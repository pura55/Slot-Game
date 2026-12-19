using UnityEngine;

/// <summary>
/// ステージプログレストラッカー
/// 
/// ステージの進捗を追跡します
/// </summary>
[CreateAssetMenu (menuName = "Battle/StageProgressTracker")]
public class StageProgressTracker : ScriptableObject
{
    #region Config
    [SerializeField] private Vector3 position = new Vector3();
    #endregion

    // (ex) get,set
    #region Properties
    public Vector3 CurrentPosition { get { return position; } private set { position = value; } }
    #endregion

    #region Public Methods
    /// @brief 座標の記録を行います
    public void RecordPosition(Vector3 position)
    {
        CurrentPosition = position;
    }
    #endregion

    #region Private Methods
    #endregion
}
