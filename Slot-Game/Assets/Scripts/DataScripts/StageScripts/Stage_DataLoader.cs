using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// class explanation
/// </summary>
public class Stage_DataLoader : DataLoaderBase
{
    // setting values: (ex)[SerializeField]
    #region Config
    [Header("スロットデータのTextAssetはこちらに入れてください")]
    [SerializeField] private List<TextAsset> textAssets;
    [SerializeField] private List<Stage_DataSo> stage_DataSo;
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
        for(int i = 0; i < textAssets.Count; i++)
        {
            // 共通のJSON読み込み機能を利用
            Stage_Data data = JsonDataLoader.Load<Stage_Data>(textAssets[i]);

            //読み込みに成功した場合
            if (data != null)
            {
                stage_DataSo[i].CopyData(data);

                Debug.Log("データが読み込まれました。");
            }
        }

      
    }


    #endregion
}
