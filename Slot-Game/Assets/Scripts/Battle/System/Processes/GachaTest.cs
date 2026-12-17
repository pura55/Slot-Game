using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ガチャ用テストクラス
/// </summary>
public class GachaTest : MonoBehaviour
{
    [SerializeField] private　LootTable table;
    [SerializeField] private int drawCount = 10000;

    [ContextMenu("Run Test")]
    private void RunTest()
    {
        var counts = new Dictionary<CharacterData, int>();

        // 1. 全キャラを0回で登録
        foreach (var entry in table.entries)
        {
            counts[entry.character] = 0;
        }

        // 2. 引いて数える
        for (int i = 0; i < drawCount; i++)
        {
            CharacterData result = table.Draw();
            counts[result]++;
        }

        // 3. 表示する
        foreach (var pair in counts)
        {
            float percent = pair.Value *100f / drawCount;
            Debug.Log($"{pair.Key.characterName}: {pair.Value}回 ({percent:F1}%)");
        }
    }
}
