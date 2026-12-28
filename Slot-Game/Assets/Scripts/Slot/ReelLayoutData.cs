using UnityEngine;

/// <summary>
/// ReelLayoutData
/// 
/// リール配列をデータ化するもの
/// </summary>
//[CreateAssetMenu(menuName = "Slot/Reel layout", fileName = "ReelLayoutData")]
public class ReelLayoutData : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    public Symbol[] left = new Symbol[21];
    public Symbol[] center = new Symbol[21];
    public Symbol[] right = new Symbol[21];
    #endregion

    #region Public Methods
    // リールの番号(0:左 1:中 2:右)から、並びを返します
    public Symbol[] Get(int reelIndex)
    {
        if (reelIndex == 0)
        {
            return left;
        }

        if (reelIndex == 1)
        {
            return center;
        }

        return right;
    }
    #endregion
}
