using UnityEngine;

/// <summary>
/// キャラクターデータ
/// </summary>
[CreateAssetMenu(menuName = "Battle/CharacterData")]
public class CharacterData : ScriptableObject
{
    public string characterName; // キャラの名前
    public int characterIndex; // キャラクターID
    public Sprite brightIcon; // 明るいアイコン
    public Sprite darkIcon; // 暗いアイコン
}
