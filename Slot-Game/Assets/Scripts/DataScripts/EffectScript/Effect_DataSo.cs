using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Effect_Scriptable")]

/// <summary>
/// class explanation
/// </summary>
public class Effect_DataSo : ScriptableObject
{
    // setting values: (ex)[SerializeField]
    #region Config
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
    public List<Effect_DataBase> Effect;

    public void CopyData(Effect_Data data)
    {
        Effect = new List<Effect_DataBase>();

        Debug.Log($"ÉRÉsÅ[Ç‹Ç≈ÇÕóàÇƒÇ‹Ç∑");

        foreach (var effect in data.Effect)
        {
            Effect_DataBase progresseffect = new Effect_DataBase();
            progresseffect.ID = effect.ID;
            progresseffect.EffectName = effect.EffectName;

            Effect.Add(progresseffect);
        }
    }

    #endregion

    #region Private Methods
    #endregion
}
