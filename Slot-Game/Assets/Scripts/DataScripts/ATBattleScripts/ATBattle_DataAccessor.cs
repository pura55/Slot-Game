using UnityEngine;

/// <summary>
/// class explanation
/// </summary>
public class ATBattle_DataAccessor : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [SerializeField] private ATBattle_DataSo atbattle_data;
    #endregion

    #region Public Methods
    //weight = ボス抽選の確立
    //dragonName = Enemy_MasterDataにあるドラゴンの名前

    public bool TryGetATLottery(int weight,out string dragonName)
    {
        //取得失敗時の初期値の設定
        dragonName = null;

        //ScriptableObjectまたはデータリストが存在しない場合は終了
        if (atbattle_data == null || atbattle_data.ATLottery == null)
        {
            return false;
        }

        //ID名が一致するデータを検索
        foreach(var item in atbattle_data.ATLottery)
        {
            if (item.weight == weight)
            {
                dragonName = item.dragonName;
                return true;
            }
        }

        //該当するIDが見つからなかった場合
        return false;
    }
    #endregion
}
