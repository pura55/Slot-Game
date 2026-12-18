using UnityEngine;

//エネミーデータを検索・取得するためのクラス
public class Enemy_DataAccessor : MonoBehaviour
{
    [SerializeField] private Enemy_DataSo enemy_Data;

    //指定されたシンボル名に対応する確率を取得
    //ID = 取得したいエネミーの名前
    //HP = エネミーの体力
    //XP = エネミーの経験値
    public bool TryGetEnemy(int ID, out int HP, out int XP, out int ATKMin, out int ATKMax, out string EnemyName)
    {
        //取得失敗時の初期値の設定
        HP = 0;
        XP = 0;
        ATKMin = 0;
        ATKMax = 0;
        EnemyName = null;

        //ScriptableObjectまたはデータリストが存在しない場合は終了
        if (enemy_Data == null ||
            enemy_Data.Enemies == null)
        {
            return false;
        }


        //ID名が一致するデータを検索
        foreach (var item in enemy_Data.Enemies)
        {
            if (item.ID == ID)
            {
                //一致したデータの確率を返す
                HP = item.HP;
                XP = item.XP;
                ATKMin = item.ATKMin;
                ATKMax = item.ATKMax;
                EnemyName = item.EnemyName;
                return true;
            }
        }

        //該当するIDが見つからなかった場合
        return false;
    }
}