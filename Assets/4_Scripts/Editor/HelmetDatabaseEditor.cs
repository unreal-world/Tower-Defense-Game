using UnityEditor;

[CustomEditor(typeof(HelmetDatabase))]
public class HelmetDatabaseEditor : GoogleSheetDatabaseEditor<HelmetDatabase, HelmetInfo>
{
    protected override string GetSheetUrl(HelmetDatabase db) => db.sheetUrl;
    protected override void ClearList(HelmetDatabase db) => db.helmetList.Clear();
    protected override void AddItem(HelmetDatabase db, HelmetInfo item) => db.helmetList.Add(item);
    protected override int GetListCount(HelmetDatabase db) => db.helmetList.Count;
    protected override string GetDataTypeName() => "helmet";
}
