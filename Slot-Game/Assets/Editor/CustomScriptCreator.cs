using UnityEditor;

/// <summary>
/// カスタムスクリプトクリエイター
/// </summary>
public static class CustomScriptCreator
{
    // テンプレートファイルのパス（環境に合わせて書き換えてください）
    private const string TemplatePath = "Assets/Editor/Templates/CustomMonoBehaviour.cs.txt";

    // Projectビューの右クリックメニュー「Create > C# Script (Custom)」を追加
    // priorityを81にすると、標準の「C# Script」のすぐ下に表示されます
    [MenuItem("Assets/Create/C# Script (Custom)", false, 81)]
    public static void CreateCustomMonoBehaviour()
    {
        // テンプレートを元に新規スクリプトを作成（デフォルト名: NewBehaviourScript.cs）
        ProjectWindowUtil.CreateScriptAssetFromTemplateFile(TemplatePath, "NewBehaviourScript.cs");
    }
}
