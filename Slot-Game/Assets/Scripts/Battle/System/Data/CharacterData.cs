using UnityEngine;

/// <summary>
/// キャラクターデータ
/// </summary>
[CreateAssetMenu(menuName = "Battle/CharacterData")]
public class CharacterData : ScriptableObject
{
    public string characterName; // キャラの名前
    public Sprite icon;
}
