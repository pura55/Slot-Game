using UnityEngine;

/// <summary>
/// class explanation
/// </summary>
public class Effect_DataLoader : DataLoaderBase
{
    // setting values: (ex)[SerializeField]
    #region Config
    [SerializeField] private Effect_DataSo effect_DataSo;
    #endregion

    // member values
    #region State
    #endregion

    // (ex) get,set
    #region Properties
    #endregion

    // default method
    #region Unity Lifecycle
    private void Awake()
    {
        LoadData();
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        
    }

    protected override void LoadData()
    {
        // 共通のJSON読み込み機能を利用
        Effect_Data data = JsonDataLoader.Load<Effect_Data>(textAsset);

        //読み込みに成功した場合
        if (data != null)
        {
            effect_DataSo.CopyData(data);

            Debug.Log("データが読み込まれました。");
        }

    }
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods
    #endregion
}
