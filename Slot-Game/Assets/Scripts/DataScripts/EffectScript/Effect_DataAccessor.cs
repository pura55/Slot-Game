using UnityEngine;

/// <summary>
/// class explanation
/// </summary>
public class Effect_DataAccesr : MonoBehaviour
{
    // setting values: (ex)[SerializeField]
    #region Config
    [SerializeField] private Effect_DataSo effect_data;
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
        
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        
    }
    #endregion

    #region Public Methods
    //ID = 仮置きの名前
    //EffectName = 設定してあるエフェクトの名前

    public bool TryGetEffect(int ID, out string EffectName)
    {
        EffectName = null;

        if(effect_data == null || effect_data.Effect == null)
        {
            return false;
        }

        foreach (var item in effect_data.Effect)
        {
            if (item.ID == ID)
            {
                EffectName = item.EffectName;
                return true;
            }
        }

        return false;
    }

    #endregion

    #region Private Methods
    #endregion
}
