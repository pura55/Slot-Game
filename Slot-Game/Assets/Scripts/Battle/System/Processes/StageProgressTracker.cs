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
    public int CurrentStage { get; private set; } // 現在のステージ

    public int CurrentWaves { get; set; } // 現在のウェーブ数
    public int CurrentWaveNumber { get; set; } // 現在のウェーブ番号
    #endregion

    #region Public Methods
    /// @brief 座標の記録を行います
    public void RecordPosition(Vector3 position) => CurrentPosition = position;
    /// @brief ステージの記録を行います
    public void RecordStage(int stage) => CurrentStage = stage;

    /// @brief ゲーム開始時にステージのリセットを行います
    public void ResetStage() => CurrentStage = 0;

    /// @brief ウェーブ番号をリセットします
    public void ResetWaveNumber() => CurrentWaveNumber = 0;
    #endregion


    #region Private Methods
    #endregion
}
