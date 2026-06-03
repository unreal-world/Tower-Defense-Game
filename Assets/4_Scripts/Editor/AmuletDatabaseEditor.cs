using UnityEditor;

[CustomEditor(typeof(AmuletDatabase))]
public class AmuletDatabaseEditor : GoogleSheetDatabaseEditor<AmuletDatabase, AmuletInfo>
{
    protected override string GetSheetUrl(AmuletDatabase db) => db.sheetUrl;
    protected override void ClearList(AmuletDatabase db) => db.amuletList.Clear();
    protected override void AddItem(AmuletDatabase db, AmuletInfo item) => db.amuletList.Add(item);
    protected override int GetListCount(AmuletDatabase db) => db.amuletList.Count;
    protected override string GetDataTypeName() => "amulet";
}
