using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Effect_Scriptable")]

/// <summary>
/// class explanation
/// </summary>
public class Effect_DataSo : ScriptableObject
{
    // member values
    #region State
    public List<Effect_DataBase> Effect;
    #endregion

    #region Public Methods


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

}
