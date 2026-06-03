using UnityEditor;

[CustomEditor(typeof(BootsDatabase))]
public class BootsDatabaseEditor : GoogleSheetDatabaseEditor<BootsDatabase, BootsInfo>
{
    protected override string GetSheetUrl(BootsDatabase db) => db.sheetUrl;
    protected override void ClearList(BootsDatabase db) => db.bootsList.Clear();
    protected override void AddItem(BootsDatabase db, BootsInfo item) => db.bootsList.Add(item);
    protected override int GetListCount(BootsDatabase db) => db.bootsList.Count;
    protected override string GetDataTypeName() => "boots";
}
