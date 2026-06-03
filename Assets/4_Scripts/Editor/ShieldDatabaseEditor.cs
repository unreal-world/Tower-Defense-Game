using UnityEditor;

[CustomEditor(typeof(ShieldDatabase))]
public class ShieldDatabaseEditor : GoogleSheetDatabaseEditor<ShieldDatabase, ShieldInfo>
{
    protected override string GetSheetUrl(ShieldDatabase db) => db.sheetUrl;
    protected override void ClearList(ShieldDatabase db) => db.shieldList.Clear();
    protected override void AddItem(ShieldDatabase db, ShieldInfo item) => db.shieldList.Add(item);
    protected override int GetListCount(ShieldDatabase db) => db.shieldList.Count;
    protected override string GetDataTypeName() => "shield";
}
