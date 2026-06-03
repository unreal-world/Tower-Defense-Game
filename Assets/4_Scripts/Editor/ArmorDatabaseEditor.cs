using UnityEditor;

[CustomEditor(typeof(ArmorDatabase))]
public class ArmorDatabaseEditor : GoogleSheetDatabaseEditor<ArmorDatabase, ArmorInfo>
{
    protected override string GetSheetUrl(ArmorDatabase db) => db.sheetUrl;
    protected override void ClearList(ArmorDatabase db) => db.armorList.Clear();
    protected override void AddItem(ArmorDatabase db, ArmorInfo item) => db.armorList.Add(item);
    protected override int GetListCount(ArmorDatabase db) => db.armorList.Count;
    protected override string GetDataTypeName() => "armor";
}
