using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(TroopDatabase))]
[InitializeOnLoad]
public class TroopDatabaseEditor : GoogleSheetDatabaseEditor<TroopDatabase, TroopInfo>
{
    static TroopDatabaseEditor()
    {
        EditorApplication.delayCall += EnsureScriptReferenceFixed;
    }

    private static void EnsureScriptReferenceFixed()
    {
        const string assetPath = "Assets/7_ScriptableObjects/TroopDatabase.asset";
        const string scriptPath = "Assets/4_Scripts/Troops/TroopDatabase.cs";

        MonoScript script = AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath);
        Object asset = AssetDatabase.LoadMainAssetAtPath(assetPath);
        if (script == null || asset == null) return;

        SerializedObject so = new SerializedObject(asset);
        SerializedProperty scriptProp = so.FindProperty("m_Script");
        if (scriptProp != null && scriptProp.objectReferenceValue != script)
        {
            scriptProp.objectReferenceValue = script;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            Debug.Log("[TroopDatabaseEditor] Đã gắn cố định MonoScript cho TroopDatabase.asset!");
        }
    }

    protected override string GetSheetUrl(TroopDatabase db) => db.sheetUrl;
    protected override void ClearList(TroopDatabase db) => db.troopList.Clear();
    protected override void AddItem(TroopDatabase db, TroopInfo item) => db.troopList.Add(item);
    protected override int GetListCount(TroopDatabase db) => db.troopList.Count;
    protected override string GetDataTypeName() => "troop";
}
