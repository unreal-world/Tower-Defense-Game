using UnityEditor;

[CustomEditor(typeof(RingDatabase))]
public class RingDatabaseEditor : GoogleSheetDatabaseEditor<RingDatabase, RingInfo>
{
    protected override string GetSheetUrl(RingDatabase db) => db.sheetUrl;
    protected override void ClearList(RingDatabase db) => db.ringList.Clear();
    protected override void AddItem(RingDatabase db, RingInfo item) => db.ringList.Add(item);
    protected override int GetListCount(RingDatabase db) => db.ringList.Count;
    protected override string GetDataTypeName() => "ring";
}
