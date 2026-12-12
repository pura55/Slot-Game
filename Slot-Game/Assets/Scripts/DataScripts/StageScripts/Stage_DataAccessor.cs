using UnityEngine;

/// <summary>
/// class explanation
/// </summary>
public class Stage_DataAccessor : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [SerializeField] private Stage_DataSo stage_data;
    #endregion

    #region Propaty
    public int WaveCount { get { return stage_data.Stage.Count; } } // ウェーブ数を返します
    #endregion


    #region Public Methods
    public bool TryGetStage(string wave, out int ID)
    {
        //取得失敗時の初期値の設定
        ID = 0;

        //ScriptableObjectまたはデータリストが存在しない場合は終了
        if(stage_data == null || stage_data.Stage == null)
        {
            return false;
        }

        //シンボル名が一致するデータを検索
        foreach (var item in stage_data.Stage)
        {
            if(item.wave == wave)
            {
                //一致したデータの確率を返す
                ID = item.ID;
                return true;
            }
        }

        //該当waveが見つからなかった場合
        return false;
    }
    #endregion

    #region Private Methods
    #endregion
}
