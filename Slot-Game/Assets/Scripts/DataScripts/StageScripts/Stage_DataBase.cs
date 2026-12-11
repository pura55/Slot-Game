using System;

/// <summary>
/// class explanation
/// </summary>

[Serializable]public class Stage_DataBase
{


    // member values
    #region State
    public string wave;     //敵が出てくるウェーブのこと
    public int ID;          //敵のID　このIDはEnemy_MasterDataを参照
    #endregion

 
}
