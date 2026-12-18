using UnityEngine;

/// <summary>
/// class explanation
/// </summary>
public class ATBattle_DataLoader : DataLoaderBase
{
    // setting values: (ex)[SerializeField]
    #region Config
    [SerializeField] private ATBattle_DataSo atbattle_Dataso;
    #endregion

    // default method
    #region Unity Lifecycle
    private void Awake()
    {
        LoadData();
    }
    #endregion

    #region Private Methods
    protected override void LoadData()
    {
        // 共通のJSON読み込み機能を利用
        ATBattle_Data data = JsonDataLoader.Load<ATBattle_Data>(textAsset);

        //読み込みに成功した場合
        if (data != null)
        {
            atbattle_Dataso.CopyData(data);

            Debug.Log("データが読み込まれました。");
        }
    }
    #endregion
}

