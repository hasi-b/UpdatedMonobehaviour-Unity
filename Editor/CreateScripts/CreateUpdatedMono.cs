using UnityEditor;

public static class CreateUpdatedMono
{
    [MenuItem("Assets/Create/C# Updated MonoBehaviour",false,0)]
    public static void Create()
    {
        string templatePath = "Packages/com.gr13f.updatedmanager/Editor/ScriptTemplates/81-C# Script-NewBehaviourScript.cs.txt";
        ProjectWindowUtil.CreateScriptAssetFromTemplateFile(templatePath, "NewUpdatedMonoBehaviour.cs");
    }
}
